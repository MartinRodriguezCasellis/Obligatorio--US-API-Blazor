using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Evento;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class EventoService(IEventoRepository repository, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria) : IEventoService
{
    public async Task<EventoDto> CrearAsync(CrearEventoDto dto, CancellationToken ct)
    {
        if (dto.ClaveCliente is { } clave && await RepetidoAsync(clave, dto, ct) is { } repetido)
            return repetido;
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var campania = await campanias.BloquearCampaniaAsync(dto.CampaniaId, ct);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, dto.CampaniaId, OperacionEmpresa.RegistrarEvento, ct);
        if (campania is null) throw new RecursoNoDisponibleException();
        if (!campania.Activo || campania.FechaFin is not null)
            throw new ConflictoAccesoException("El alta normal de eventos requiere una campaña activa y abierta.");
        await repository.BloquearTipoAsync(dto.TipoEventoId, ct);
        await ValidarTipoAsync(dto.TipoEventoId, true, ct);
        ValidarFecha(dto.FechaHoraOcurrencia!.Value, campania);
        var evento = new Evento { CampaniaId = campania.Id, RegistradoPorId = permisos.UsuarioId, ClaveCliente = dto.ClaveCliente };
        Aplicar(evento, dto);
        repository.Agregar(evento);
        await repository.GuardarAsync(ct);
        var respuesta = Mapear(evento);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Evento", evento.Id, null, respuesta, ct);
        await tx.ConfirmarAsync(ct);
        return respuesta;
    }
    private async Task<EventoDto?> RepetidoAsync(Guid clave, CrearEventoDto dto, CancellationToken ct)
    {
        await permisos.ExigirAutenticadoAsync(ct);
        var existente = await repository.ObtenerPorClaveAsync(permisos.UsuarioId, clave, ct);
        if (existente is null) return null;
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, existente.Id, OperacionEmpresa.Leer, ct);
        var esperado = new Evento { CampaniaId = dto.CampaniaId };
        Aplicar(esperado, dto);
        if (existente.CampaniaId != esperado.CampaniaId || existente.TipoEventoId != esperado.TipoEventoId ||
            existente.FechaHoraOcurrencia != esperado.FechaHoraOcurrencia || existente.Latitud != esperado.Latitud ||
            existente.Longitud != esperado.Longitud || existente.Descripcion != esperado.Descripcion)
            throw new ConflictoAccesoException("La ClaveCliente ya se usó para otro evento con datos distintos.");
        return Mapear(existente);
    }
    public async Task<IReadOnlyList<EventoDto>> ListarAsync(int empresaId, int? campaniaId, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        if (campaniaId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campaniaId.Value, OperacionEmpresa.Leer, ct) != empresaId)
            throw new RecursoNoDisponibleException();
        return (await repository.ListarAsync(empresaId, campaniaId, ct)).Select(Mapear).ToList();
    }
    public async Task<EventoDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, id, OperacionEmpresa.Leer, ct);
        var evento = await repository.ObtenerAsync(id, ct);
        return evento is null ? null : Mapear(evento);
    }
    public async Task<bool> ActualizarAsync(int id, ActualizarEventoDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (campania, empresaId, actual) = await ContextoEscrituraAsync(id, ct);
        foreach (var tipoId in new[] { actual.TipoEventoId, dto.TipoEventoId }.Distinct().Order())
            await repository.BloquearTipoAsync(tipoId, ct);
        var evento = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        await ValidarTipoAsync(dto.TipoEventoId, evento.TipoEventoId != dto.TipoEventoId, ct);
        ValidarFecha(dto.FechaHoraOcurrencia!.Value, campania);
        var antes = Mapear(evento);
        Aplicar(evento, dto);
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Evento", evento.Id, antes, Mapear(evento), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
    public async Task<bool> DarDeBajaAsync(int id, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (_, empresaId, actual) = await ContextoEscrituraAsync(id, ct);
        await repository.BloquearTipoAsync(actual.TipoEventoId, ct);
        var evento = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (await repository.TieneTareasValidasAsync(id, ct))
            throw new ConflictoAccesoException("No se puede inactivar un evento con tareas válidas asociadas.");
        var antes = Mapear(evento);
        evento.Activo = false;
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Evento", evento.Id, antes, Mapear(evento), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
    private async Task<(Campania Campania, int EmpresaId, Evento Evento)> ContextoEscrituraAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, id, OperacionEmpresa.Leer, ct);
        var inicial = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var campania = await campanias.BloquearCampaniaAsync(inicial.CampaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, OperacionEmpresa.CorregirEvento, ct);
        var actual = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (actual.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        return (campania, empresaId, actual);
    }
    private async Task ValidarTipoAsync(int id, bool exigirActivo, CancellationToken ct)
    {
        var tipo = await repository.ObtenerTipoAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (exigirActivo && !tipo.Activo) throw Invalido("El tipo de evento debe estar activo para utilizarlo.", nameof(DatosEventoDto.TipoEventoId));
    }
    private static void ValidarFecha(DateTimeOffset fecha, Campania campania) =>
        FechasAgricolas.ValidarPeriodo(fecha, campania.FechaInicio, campania.FechaFin, nameof(DatosEventoDto.FechaHoraOcurrencia));
    private static void Aplicar(Evento e, DatosEventoDto dto)
    {
        e.TipoEventoId = dto.TipoEventoId;
        e.FechaHoraOcurrencia = FechasAgricolas.NormalizarUtc(dto.FechaHoraOcurrencia!.Value);
        e.Latitud = dto.Latitud!.Value; e.Longitud = dto.Longitud!.Value;
        e.Descripcion = dto.Descripcion;
    }
    private static ValidationException Invalido(string mensaje, string campo) => new(new ValidationResult(mensaje, [campo]), null, null);
    private static EventoDto Mapear(Evento e) => new(e.Id, e.CampaniaId, e.TipoEventoId, e.RegistradoPorId,
        new DateTimeOffset(DateTime.SpecifyKind(e.FechaHoraOcurrencia, DateTimeKind.Utc)), e.Latitud, e.Longitud, e.Descripcion, e.Activo);
}
