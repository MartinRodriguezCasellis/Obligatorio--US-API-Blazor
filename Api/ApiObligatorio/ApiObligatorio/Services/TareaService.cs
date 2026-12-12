using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Tarea;
using ApiObligatorio.DTOs.Validaciones;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class TareaService(ITareaRepository repository, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria, TimeProvider reloj) : ITareaService
{
    public async Task<TareaDto> CrearAsync(CrearTareaDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var campania = await campanias.BloquearCampaniaAsync(dto.CampaniaId, ct);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, dto.CampaniaId, OperacionEmpresa.RegistrarTarea, ct);
        if (campania is null) throw new RecursoNoDisponibleException();
        ExigirCampaniaAbierta(campania);
        FechasAgricolas.ValidarPeriodo(dto.FechaHoraCreacion!.Value, campania.FechaInicio, campania.FechaFin, nameof(dto.FechaHoraCreacion));
        await repository.BloquearTipoAsync(dto.TipoTareaId, ct);
        var (tipo, evento) = await ValidarReferenciasAsync(dto, campania.Id, empresaId, ct);
        var tarea = new Tarea { CampaniaId = campania.Id, CreadaPorId = permisos.UsuarioId,
            FechaHoraCreacion = FechasAgricolas.NormalizarUtc(dto.FechaHoraCreacion.Value), Estado = "Pendiente", Activo = true, Version = 1 };
        Aplicar(tarea, dto);
        repository.Agregar(tarea);
        await repository.GuardarAsync(ct);
        var respuesta = Mapear(tarea, tipo, evento);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Tarea", tarea.Id, null, respuesta, ct);
        await tx.ConfirmarAsync(ct);
        return respuesta;
    }
    public async Task<IReadOnlyList<TareaDto>> ListarAsync(int empresaId, int? campaniaId, int? eventoOrigenId, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        if (campaniaId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campaniaId.Value, OperacionEmpresa.Leer, ct) != empresaId)
            throw new RecursoNoDisponibleException();
        if (eventoOrigenId.HasValue)
        {
            if (await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, eventoOrigenId.Value, OperacionEmpresa.Leer, ct) != empresaId)
                throw new RecursoNoDisponibleException();
            var evento = await repository.ObtenerEventoAsync(eventoOrigenId.Value, ct) ?? throw new RecursoNoDisponibleException();
            if (campaniaId.HasValue && evento.CampaniaId != campaniaId.Value) throw new RecursoNoDisponibleException();
        }
        return (await repository.ListarAsync(empresaId, campaniaId, eventoOrigenId, ct)).Select(t => Mapear(t, t.TipoTarea, t.EventoOrigen)).ToList();
    }
    public async Task<TareaDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, id, OperacionEmpresa.Leer, ct);
        var tarea = await repository.ObtenerAsync(id, ct);
        return tarea is null ? null : Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
    }
    public async Task<bool> ActualizarAsync(int id, ActualizarTareaDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (campania, empresaId, actual) = await ContextoAsync(id, ct);
        foreach (var tipoId in new[] { actual.TipoTareaId, dto.TipoTareaId }.Distinct().Order()) await repository.BloquearTipoAsync(tipoId, ct);
        var tarea = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        await ExigirEditableAsync(tarea, campania, ct);
        var (tipo, evento) = await ValidarReferenciasAsync(dto, campania.Id, empresaId, ct);
        var antes = Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        Aplicar(tarea, dto);
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Tarea", tarea.Id, antes, Mapear(tarea, tipo, evento), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
    public async Task<bool> DarDeBajaAsync(int id, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (campania, empresaId, actual) = await ContextoAsync(id, ct);
        await repository.BloquearTipoAsync(actual.TipoTareaId, ct);
        var tarea = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        await ExigirEditableAsync(tarea, campania, ct);
        var antes = Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        tarea.Activo = false;
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Tarea", tarea.Id, antes, Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
    public Task FinalizarAsync(int id, CancellationToken ct) => CerrarAsync(id, null, ct);
    public Task CancelarAsync(int id, CancelarTareaDto dto, CancellationToken ct) => CerrarAsync(id, dto, ct);

    private async Task CerrarAsync(int id, CancelarTareaDto? cancelacion, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (campania, empresa, inicial) = await ContextoAsync(id, ct);
        await repository.BloquearTipoAsync(inicial.TipoTareaId, ct);
        var tarea = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        ExigirCampaniaAbierta(campania);
        if (!tarea.Activo || tarea.Estado is not ("Pendiente" or "EnCurso"))
            throw new ConflictoAccesoException("Solo se pueden cerrar tareas activas Pendientes o EnCurso; no se permite repetir ni corregir un cierre.");
        if (!tarea.CostoTotal.HasValue) throw new ConflictoAccesoException("Debe informar el costo global antes de cerrar la tarea; cero es un costo conocido.");
        if (cancelacion is null && (tarea.Estado != "EnCurso" || !tarea.Ejecuciones.Any(e => e.Activo)))
            throw new ConflictoAccesoException("Finalizar requiere tarea EnCurso y al menos una jornada activa.");
        if (tarea.TipoTarea.Codigo == "COSECHA")
        {
            if (cancelacion is null) throw new ConflictoAccesoException("Use la finalización específica de cosecha para confirmar tarea, cultivo y campaña cuando corresponda.");
            if (await repository.TieneEfectosPosterioresAsync(tarea.Id, ct))
                throw new ConflictoAccesoException("La cosecha tiene producción informada o efectos posteriores; no admite cancelación simple.");
        }
        var descripcion = tarea.Descripcion;
        if (cancelacion is not null)
        {
            descripcion += "\n\nMotivo de cancelación: " + cancelacion.Motivo;
            if (!new TextUtf8Attribute().IsValid(descripcion))
                throw Invalido("La descripción original y el motivo completo superan los 65535 bytes de TEXT UTF-8.", nameof(cancelacion.Motivo));
        }
        var cierre = FechasAgricolas.NormalizarUtc(reloj.GetUtcNow());
        if (cierre < tarea.FechaHoraCreacion)
            throw new ConflictoAccesoException("La confirmación del servidor precede a la creación original de la tarea; no se puede cerrar con una fecha inventada.");
        var antes = Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        tarea.Estado = cancelacion is null ? "Realizada" : "Cancelada";
        tarea.Descripcion = descripcion; tarea.CerradaPorId = permisos.UsuarioId; tarea.FechaHoraCierre = cierre;
        await repository.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Tarea", tarea.Id, antes, Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen), ct);
        await tx.ConfirmarAsync(ct);
    }
    private async Task<(Campania, int, Tarea)> ContextoAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, id, OperacionEmpresa.Leer, ct);
        var inicial = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var campania = await campanias.BloquearCampaniaAsync(inicial.CampaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, OperacionEmpresa.CorregirTarea, ct);
        var actual = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (actual.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        return (campania, empresa, actual);
    }
    private static void ExigirCampaniaAbierta(Campania campania)
    {
        if (!campania.Activo || campania.FechaFin is not null) throw new ConflictoAccesoException("La operación requiere una campaña activa y abierta.");
    }
    private async Task ExigirEditableAsync(Tarea tarea, Campania campania, CancellationToken ct)
    {
        ExigirCampaniaAbierta(campania);
        if (!tarea.Activo || tarea.Estado != "Pendiente") throw new ConflictoAccesoException("Solo se pueden corregir o inactivar tareas activas y Pendientes.");
        if (tarea.CostoTotal.HasValue) throw new ConflictoAccesoException("La tarea tiene costo informado; utilice la corrección específica de costo antes de cambiar su contexto o inactivarla.");
        if (await repository.TieneDependenciasAsync(tarea.Id, ct)) throw new ConflictoAccesoException("La tarea tiene registros dependientes, incluidos los históricos.");
    }
    private async Task<(TipoTarea, Evento?)> ValidarReferenciasAsync(DatosTareaDto dto, int campaniaId, int empresaId, CancellationToken ct)
    {
        var tipo = await repository.ObtenerTipoAsync(dto.TipoTareaId, ct) ?? throw new RecursoNoDisponibleException();
        if (!tipo.Activo) throw Invalido("El tipo de tarea debe estar activo.", nameof(dto.TipoTareaId));
        Evento? evento = null;
        if (dto.EventoOrigenId is { } eventoId)
        {
            if (await permisos.ExigirRecursoAsync(RecursoEmpresa.Evento, eventoId, OperacionEmpresa.Leer, ct) != empresaId) throw new RecursoNoDisponibleException();
            evento = await repository.ObtenerEventoAsync(eventoId, ct) ?? throw new RecursoNoDisponibleException();
            if (evento.CampaniaId != campaniaId) throw Invalido("El evento debe pertenecer a la misma campaña.", nameof(dto.EventoOrigenId));
            if (!evento.Activo) throw Invalido("El evento debe estar activo.", nameof(dto.EventoOrigenId));
        }
        if (dto.ContratistaId is { } contratistaId)
        {
            var contratista = await repository.ObtenerContratistaAsync(contratistaId, ct) ?? throw new RecursoNoDisponibleException();
            if (contratista.EmpresaId != empresaId) throw new RecursoNoDisponibleException();
            if (!contratista.Activo) throw Invalido("El contratista debe estar activo.", nameof(dto.ContratistaId));
        }
        return (tipo, evento);
    }
    private static void Aplicar(Tarea tarea, DatosTareaDto dto)
    {
        tarea.TipoTareaId = dto.TipoTareaId; tarea.EventoOrigenId = dto.EventoOrigenId; tarea.ContratistaId = dto.ContratistaId;
        tarea.Descripcion = dto.Descripcion; tarea.Latitud = dto.Latitud; tarea.Longitud = dto.Longitud;
        tarea.SuperficieObjetivoHa = dto.SuperficieObjetivoHa;
    }
    private static TareaDto Mapear(Tarea t, TipoTarea tipo, Evento? evento) => TareasPresentacion.Mapear(t, tipo, evento);
    private static ValidationException Invalido(string mensaje, string campo) => new(new ValidationResult(mensaje, [campo]), null, null);
}
