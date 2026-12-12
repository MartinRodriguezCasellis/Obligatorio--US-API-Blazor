using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Fotografia;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class FotografiaService(IFotografiaRepository repository, IEventoRepository eventos,
    IEjecucionRepository ejecuciones, ITareaRepository tareas, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria, IAlmacenamientoFotografias almacenamiento,
    ILogger<FotografiaService> logger) : IFotografiaService
{
    public const int MaximoBytes = 10 * 1024 * 1024;

    public async Task<FotografiaDto> CrearAsync(CrearFotografiaDto dto, CancellationToken ct)
    {
        Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);
        if (dto.ClaveCliente is { } clave && await RepetidaAsync(clave, dto, ct) is { } repetida)
            return repetida;
        var inicial = await ContextoInicialAsync(dto.EventoId, dto.EjecucionTareaId, ct);
        await permisos.ExigirEmpresaAsync(inicial.Empresa, OperacionEmpresa.CargarFotografia, ct);
        var (original, extension) = await LeerOriginalAsync(dto.Archivo!, ct);
        FotografiaPendiente? archivo = null;
        var commitIntentado = false;
        try
        {
            using var contenido = new MemoryStream(original, writable: false);
            archivo = await almacenamiento.PrepararAsync(contenido, extension, ct);
            await almacenamiento.SubirAsync(archivo, ct);
            await using var tx = await permisos.IniciarEscrituraAsync(ct);
            var empresa = await BloquearContextoAsync(dto.EventoId, dto.EjecucionTareaId, OperacionEmpresa.CargarFotografia, exigirActivos: true, ct);
            var fotografia = new Fotografia {
                EventoId = dto.EventoId, EjecucionTareaId = dto.EjecucionTareaId, TomadaPorId = permisos.UsuarioId,
                FechaHoraToma = FechasAgricolas.NormalizarUtc(dto.FechaValidada()), Latitud = dto.LatitudValidada(),
                Longitud = dto.LongitudValidada(), ClaveArchivo = archivo.ClaveArchivo, Activo = true,
                ClaveCliente = dto.ClaveCliente };
            repository.Agregar(fotografia);
            await repository.GuardarAsync(ct);
            var respuesta = Mapear(fotografia);
            await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Fotografia", fotografia.Id, null, respuesta, ct);
            ct.ThrowIfCancellationRequested();
            commitIntentado = true;
            await tx.ConfirmarAsync(ct);
            return respuesta;
        }
        catch
        {
            if (archivo is not null && !commitIntentado)
            {
                try { await almacenamiento.BorrarNuevoAsync(archivo); }
                catch (Exception error) { logger.LogError(error, "Revisar el archivo nuevo {ClaveArchivo}: falló su limpieza tras un rechazo de carga.", archivo.ClaveArchivo); }
            }
            else if (archivo is not null)
                logger.LogWarning("Confirmación incierta de fotografía {ClaveArchivo}; conservar el archivo y revisar MySQL antes de cualquier limpieza.", archivo.ClaveArchivo);
            throw;
        }
    }

    public async Task<IReadOnlyList<FotografiaDto>> ListarAsync(int empresaId, int? eventoId, int? ejecucionTareaId, bool incluirInactivas, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        if (eventoId.HasValue && ejecucionTareaId.HasValue)
            throw Invalido("Filtre por un solo contexto.", nameof(eventoId), nameof(ejecucionTareaId));
        if (eventoId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, eventoId.Value, OperacionEmpresa.Leer, ct) != empresaId ||
            ejecucionTareaId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Ejecucion, ejecucionTareaId.Value, OperacionEmpresa.Leer, ct) != empresaId)
            throw new RecursoNoDisponibleException();
        return (await repository.ListarAsync(empresaId, eventoId, ejecucionTareaId, incluirInactivas, ct)).Select(Mapear).ToList();
    }
    public async Task<FotografiaDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        var fotografia = await ExigirFotografiaAsync(id, ct);
        return Mapear(fotografia);
    }
    public async Task<DescargaFotografia> DescargarAsync(int id, CancellationToken ct)
    {
        var fotografia = await ExigirFotografiaAsync(id, ct);
        var contenido = await almacenamiento.AbrirAsync(fotografia.ClaveArchivo, ct);
        var firma = new byte[8];
        var leidos = await contenido.ReadAtLeastAsync(firma, firma.Length, throwOnEndOfStream: false, ct);
        contenido.Position = 0;
        var png = firma.AsSpan(0, leidos).StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        if (!png && !firma.AsSpan(0, leidos).StartsWith(new byte[] { 255, 216, 255 }))
        {
            await contenido.DisposeAsync();
            throw new IOException("El original descargado no tiene una firma JPEG o PNG compatible.");
        }
        return new(contenido, png ? "image/png" : "image/jpeg", $"fotografia-{id}{(png ? ".png" : ".jpg")}");
    }
    public async Task<bool> DarDeBajaAsync(int id, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var inicial = await ExigirFotografiaAsync(id, ct);
        var empresa = await BloquearContextoAsync(inicial.EventoId, inicial.EjecucionTareaId, OperacionEmpresa.CorregirTarea, exigirActivos: false, ct);
        var fotografia = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (fotografia.EventoId != inicial.EventoId || fotografia.EjecucionTareaId != inicial.EjecucionTareaId)
            throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (!fotografia.Activo) throw new ConflictoAccesoException("La fotografía ya está inactiva.");
        var antes = Mapear(fotografia);
        fotografia.Activo = false;
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Fotografia", id, antes, Mapear(fotografia), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
    private async Task<FotografiaDto?> RepetidaAsync(Guid clave, CrearFotografiaDto dto, CancellationToken ct)
    {
        await permisos.ExigirAutenticadoAsync(ct);
        var existente = await repository.ObtenerPorClaveAsync(permisos.UsuarioId, clave, ct);
        if (existente is null) return null;
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Fotografia, existente.Id, OperacionEmpresa.Leer, ct);
        if (existente.EventoId != dto.EventoId || existente.EjecucionTareaId != dto.EjecucionTareaId ||
            existente.FechaHoraToma != FechasAgricolas.NormalizarUtc(dto.FechaValidada()) ||
            existente.Latitud != dto.LatitudValidada() || existente.Longitud != dto.LongitudValidada())
            throw new ConflictoAccesoException("La ClaveCliente ya se usó para otra fotografía con datos distintos.");
        return Mapear(existente);
    }
    private async Task<Fotografia> ExigirFotografiaAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Fotografia, id, OperacionEmpresa.Leer, ct);
        return await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
    }
    private async Task<(int Campania, int Empresa, int? Tarea)> ContextoInicialAsync(int? eventoId, int? ejecucionId, CancellationToken ct)
    {
        if (eventoId.HasValue)
        {
            var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, eventoId.Value, OperacionEmpresa.Leer, ct);
            var evento = await eventos.ObtenerAsync(eventoId.Value, ct) ?? throw new RecursoNoDisponibleException();
            return (evento.CampaniaId, empresa, null);
        }
        var ambito = await permisos.ExigirRecursoAsync(RecursoEmpresa.Ejecucion, ejecucionId!.Value, OperacionEmpresa.Leer, ct);
        var ejecucion = await ejecuciones.ObtenerAsync(ejecucionId.Value, ct) ?? throw new RecursoNoDisponibleException();
        return (ejecucion.Tarea.CampaniaId, ambito, ejecucion.TareaId);
    }
    private async Task<int> BloquearContextoAsync(int? eventoId, int? ejecucionId, OperacionEmpresa operacion, bool exigirActivos, CancellationToken ct)
    {
        var inicial = await ContextoInicialAsync(eventoId, ejecucionId, ct);
        var campania = await campanias.BloquearCampaniaAsync(inicial.Campania, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, operacion, ct);
        if (empresa != inicial.Empresa) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (exigirActivos && !campania.Activo) throw new ConflictoAccesoException("La campaña debe estar activa para adjuntar evidencia nueva.");
        if (eventoId.HasValue)
        {
            var evento = await eventos.BloquearAsync(eventoId.Value, ct) ?? throw new RecursoNoDisponibleException();
            if (evento.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
            if (exigirActivos && !evento.Activo) throw new ConflictoAccesoException("El evento debe estar activo para adjuntar evidencia nueva.");
        }
        else
        {
            var tarea = await tareas.BloquearAsync(inicial.Tarea!.Value, ct) ?? throw new RecursoNoDisponibleException();
            var ejecucion = await ejecuciones.BloquearAsync(ejecucionId!.Value, ct) ?? throw new RecursoNoDisponibleException();
            if (tarea.CampaniaId != campania.Id || ejecucion.TareaId != tarea.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
            if (exigirActivos && (!tarea.Activo || !ejecucion.Activo)) throw new ConflictoAccesoException("La tarea y la jornada deben estar activas para adjuntar evidencia nueva.");
        }
        return empresa;
    }
    private static async Task<(byte[] Contenido, string Extension)> LeerOriginalAsync(IFormFile archivo, CancellationToken ct)
    {
        if (archivo.Length > MaximoBytes) throw new LimiteFotografiaException();
        using var memoria = new MemoryStream();
        await using var entrada = archivo.OpenReadStream();
        var bloque = new byte[65536]; int leidos;
        while ((leidos = await entrada.ReadAsync(bloque, ct)) > 0)
        {
            if (memoria.Length + leidos > MaximoBytes) throw new LimiteFotografiaException();
            memoria.Write(bloque, 0, leidos);
        }
        var bytes = memoria.ToArray();
        if (bytes.Length == 0) throw Invalido("El archivo no puede estar vacío.", nameof(CrearFotografiaDto.Archivo));
        if (bytes.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return (bytes, ".png");
        if (bytes.AsSpan().StartsWith(new byte[] { 255, 216, 255 })) return (bytes, ".jpg");
        throw Invalido("La firma del archivo debe corresponder a JPEG o PNG.", nameof(CrearFotografiaDto.Archivo));
    }
    private static ValidationException Invalido(string mensaje, params string[] campos) => new(new ValidationResult(mensaje, campos), null, null);
    private FotografiaDto Mapear(Fotografia fotografia) => new(fotografia.Id, fotografia.EventoId, fotografia.EjecucionTareaId,
        fotografia.TomadaPorId, new DateTimeOffset(DateTime.SpecifyKind(fotografia.FechaHoraToma, DateTimeKind.Utc)),
        fotografia.Latitud, fotografia.Longitud, fotografia.ClaveArchivo, fotografia.Activo, almacenamiento.ObtenerUrl(fotografia.ClaveArchivo));
}
