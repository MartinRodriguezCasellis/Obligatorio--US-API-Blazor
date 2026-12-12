using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Ejecucion;
using ApiObligatorio.DTOs.Tarea;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class EjecucionService(IEjecucionRepository repository, ITareaRepository tareas, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria, IRecursosTareaService recursos) : IEjecucionService
{
    public async Task<IReadOnlyList<EjecutorDisponibleDto>> ListarEjecutoresDisponiblesAsync(int tareaId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        await permisos.ExigirEmpresaAsync(empresa, OperacionEmpresa.RegistrarEjecucion, ct);
        var tarea = await tareas.ObtenerAsync(tareaId, ct) ?? throw new RecursoNoDisponibleException();
        if (tarea.ContratistaId.HasValue) return [];

        int? soloUsuario = null;
        try { await permisos.ExigirEmpresaAsync(empresa, OperacionEmpresa.CorregirEjecucion, ct); }
        catch (AccesoDenegadoException) { soloUsuario = permisos.UsuarioId; }
        return (await repository.ListarEjecutoresDisponiblesAsync(empresa, soloUsuario, ct))
            .Select(u => new EjecutorDisponibleDto(u.Id, u.NombreCompleto)).ToList();
    }

    public async Task<EjecucionDto> CrearAsync(CrearEjecucionDto dto, CancellationToken ct)
    {
        if (dto.ClaveCliente is { } clave && await RepetidaAsync(clave, dto, ct) is { } repetida)
            return repetida;
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, campania, empresa) = await ContextoTareaAsync(dto.TareaId, OperacionEmpresa.RegistrarEjecucion, ct);
        FechasAgricolas.ValidarPeriodo(dto.FechaHoraRealizacion!.Value, campania.FechaInicio, campania.FechaFin, nameof(dto.FechaHoraRealizacion));
        await ValidarEjecutorAsync(dto.RealizadaPorId, null, tarea, empresa, ct);
        var antes = TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        var e = new EjecucionTarea { TareaId = tarea.Id, Tarea = tarea, RegistradaPorId = permisos.UsuarioId, Activo = true, Version = 1, ClaveCliente = dto.ClaveCliente };
        Aplicar(e, dto); repository.Agregar(e); await repository.GuardarAsync(ct);
        await RecalcularAsync(tarea, ct);
        await recursos.AcumularAsync(tarea.Id, dto.InsumosUtilizados, dto.MaquinariaUtilizadaIds, ct);
        var respuesta = Mapear(e, tarea.ContratistaId);
        await AuditarAsync(e, respuesta, null, tarea, antes, empresa, ct);
        await tx.ConfirmarAsync(ct); return respuesta;
    }
    private async Task<EjecucionDto?> RepetidaAsync(Guid clave, CrearEjecucionDto dto, CancellationToken ct)
    {
        await permisos.ExigirAutenticadoAsync(ct);
        var existente = await repository.ObtenerPorClaveAsync(permisos.UsuarioId, clave, ct);
        if (existente is null) return null;
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Ejecucion, existente.Id, OperacionEmpresa.Leer, ct);
        var esperada = new EjecucionTarea { TareaId = dto.TareaId };
        Aplicar(esperada, dto);
        if (existente.TareaId != esperada.TareaId || existente.FechaHoraRealizacion != esperada.FechaHoraRealizacion ||
            existente.RealizadaPorId != esperada.RealizadaPorId || existente.SuperficieTrabajadaHa != esperada.SuperficieTrabajadaHa ||
            existente.Observaciones != esperada.Observaciones)
            throw new ConflictoAccesoException("La ClaveCliente ya se usó para otra jornada con datos distintos.");
        return Mapear(existente, existente.Tarea.ContratistaId);
    }
    public async Task<IReadOnlyList<EjecucionDto>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        if (tareaId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId.Value, OperacionEmpresa.Leer, ct) != empresaId) throw new RecursoNoDisponibleException();
        return (await repository.ListarAsync(empresaId, tareaId, ct)).Select(e => Mapear(e, e.Tarea.ContratistaId)).ToList();
    }
    public async Task<EjecucionDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Ejecucion, id, OperacionEmpresa.Leer, ct);
        var e = await repository.ObtenerAsync(id, ct); return e is null ? null : Mapear(e, e.Tarea.ContratistaId);
    }
    public async Task<bool> ActualizarAsync(int id, ActualizarEjecucionDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, campania, empresa, e) = await ContextoJornadaAsync(id, ct);
        await ExigirSinEfectosAsync(tarea.Id, ct);
        FechasAgricolas.ValidarPeriodo(dto.FechaHoraRealizacion!.Value, campania.FechaInicio, campania.FechaFin, nameof(dto.FechaHoraRealizacion));
        await ValidarEjecutorAsync(dto.RealizadaPorId, e.RealizadaPorId, tarea, empresa, ct);
        var antesTarea = TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen); var antes = Mapear(e, tarea.ContratistaId);
        Aplicar(e, dto); await repository.GuardarAsync(ct); await RecalcularAsync(tarea, ct);
        await AuditarAsync(e, Mapear(e, tarea.ContratistaId), antes, tarea, antesTarea, empresa, ct);
        await tx.ConfirmarAsync(ct); return true;
    }
    public async Task<bool> DarDeBajaAsync(int id, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, _, empresa, e) = await ContextoJornadaAsync(id, ct);
        if (!e.Activo) throw new ConflictoAccesoException("La jornada ya está inactiva.");
        await ExigirSinEfectosAsync(tarea.Id, ct);
        var antesTarea = TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen); var antes = Mapear(e, tarea.ContratistaId);
        e.Activo = false; await repository.GuardarAsync(ct); await RecalcularAsync(tarea, ct);
        await AuditarAsync(e, Mapear(e, tarea.ContratistaId), antes, tarea, antesTarea, empresa, ct);
        await tx.ConfirmarAsync(ct); return true;
    }
    private async Task<(Tarea, Campania, int)> ContextoTareaAsync(int id, OperacionEmpresa operacion, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, id, OperacionEmpresa.Leer, ct);
        var inicial = await tareas.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var campania = await campanias.BloquearCampaniaAsync(inicial.CampaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, operacion, ct);
        var tarea = await tareas.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (tarea.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (!tarea.Activo || tarea.Estado is not ("Pendiente" or "EnCurso") || !campania.Activo || campania.FechaFin.HasValue)
            throw new ConflictoAccesoException("La operación requiere tarea activa Pendiente/EnCurso y campaña activa y abierta.");
        return (tarea, campania, empresa);
    }
    private async Task<(Tarea, Campania, int, EjecucionTarea)> ContextoJornadaAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Ejecucion, id, OperacionEmpresa.Leer, ct);
        var inicial = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var (tarea, campania, empresa) = await ContextoTareaAsync(inicial.TareaId, OperacionEmpresa.CorregirEjecucion, ct);
        var e = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (e.TareaId != tarea.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        return (tarea, campania, empresa, e);
    }
    private async Task ValidarEjecutorAsync(int? id, int? anterior, Tarea tarea, int empresa, CancellationToken ct)
    {
        if (tarea.ContratistaId.HasValue && id.HasValue) throw Invalido("El trabajo externo identifica al contratista de la tarea; no admite ejecutor interno.", nameof(DatosEjecucionDto.RealizadaPorId));
        if (!id.HasValue || id == anterior) return;
        if (id.Value != permisos.UsuarioId) await permisos.ExigirEmpresaAsync(empresa, OperacionEmpresa.CorregirEjecucion, ct);
        var usuario = await repository.BloquearEjecutorAsync(id.Value, ct) ?? throw new RecursoNoDisponibleException();
        if (!await repository.TieneAccesoEjecutorAsync(id.Value, empresa, ct)) throw new RecursoNoDisponibleException();
        if (!usuario.Activo) throw Invalido("El ejecutor seleccionado debe estar activo.", nameof(DatosEjecucionDto.RealizadaPorId));
    }
    private async Task ExigirSinEfectosAsync(int id, CancellationToken ct)
    {
        if (await repository.TieneEfectosPosterioresAsync(id, ct)) throw new ConflictoAccesoException("La tarea tiene efectos posteriores de cosecha o evaluación; requiere el futuro flujo autorizado.");
    }
    private async Task RecalcularAsync(Tarea tarea, CancellationToken ct)
    {
        var activas = await repository.ContarActivasAsync(tarea.Id, ct);
        if (activas == 0 && await repository.TieneRecursosActivosAsync(tarea.Id, ct))
            throw new ConflictoAccesoException("No se puede dejar la tarea sin jornadas activas mientras tenga insumos o maquinaria utilizados activos.");
        tarea.Estado = activas == 0 ? "Pendiente" : "EnCurso"; await tareas.GuardarAsync(ct);
    }
    private async Task AuditarAsync(EjecucionTarea e, EjecucionDto despues, EjecucionDto? antes, Tarea tarea, TareaDto antesTarea, int empresa, CancellationToken ct)
    {
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "EjecucionTarea", e.Id, antes, despues, ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Tarea", tarea.Id, antesTarea, TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen), ct);
    }
    private static void Aplicar(EjecucionTarea e, DatosEjecucionDto dto)
    {
        e.FechaHoraRealizacion = FechasAgricolas.NormalizarUtc(dto.FechaHoraRealizacion!.Value); e.RealizadaPorId = dto.RealizadaPorId;
        e.SuperficieTrabajadaHa = dto.SuperficieTrabajadaHa; e.Observaciones = dto.Observaciones;
    }
    private static EjecucionDto Mapear(EjecucionTarea e, int? contratista) => new(e.Id, e.TareaId,
        new DateTimeOffset(DateTime.SpecifyKind(e.FechaHoraRealizacion, DateTimeKind.Utc)), e.RealizadaPorId, e.RegistradaPorId, e.SuperficieTrabajadaHa, e.Observaciones, e.Activo, contratista);
    private static ValidationException Invalido(string mensaje, string campo) => new(new ValidationResult(mensaje, [campo]), null, null);
}
