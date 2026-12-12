using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Evaluacion;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class EvaluacionService(IEvaluacionRepository repository, ITareaRepository tareas,
    ICampaniaRepository campanias, IPermisosService permisos, IAuditoriaService auditoria) : IEvaluacionService
{
    public async Task<EvaluacionDto> CrearAsync(CrearEvaluacionDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, empresa) = await ContextoTareaAsync(dto.TareaId, ct);
        ValidarFecha(dto, tarea);
        var evaluacion = new EvaluacionTarea { TareaId = tarea.Id, EvaluadaPorId = permisos.UsuarioId, Activo = true };
        Aplicar(evaluacion, dto);
        repository.Agregar(evaluacion);
        await repository.GuardarAsync(ct);
        var respuesta = Mapear(evaluacion);
        await AuditarAsync(empresa, evaluacion.Id, null, respuesta, ct);
        await tx.ConfirmarAsync(ct);
        return respuesta;
    }

    public async Task<IReadOnlyList<EvaluacionDto>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        if (tareaId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId.Value, OperacionEmpresa.Leer, ct) != empresaId)
            throw new RecursoNoDisponibleException();
        return (await repository.ListarAsync(empresaId, tareaId, ct)).Select(Mapear).ToList();
    }

    public async Task<EvaluacionDto?> ObtenerAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Evaluacion, id, OperacionEmpresa.Leer, ct);
        var evaluacion = await repository.ObtenerAsync(id, ct);
        return evaluacion is null ? null : Mapear(evaluacion);
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarEvaluacionDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (evaluacion, tarea, empresa) = await ContextoEvaluacionAsync(id, ct);
        ValidarFecha(dto, tarea);
        var antes = Mapear(evaluacion);
        Aplicar(evaluacion, dto);
        await repository.GuardarAsync(ct);
        await AuditarAsync(empresa, id, antes, Mapear(evaluacion), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (evaluacion, _, empresa) = await ContextoEvaluacionAsync(id, ct);
        var antes = Mapear(evaluacion);
        evaluacion.Activo = false;
        await repository.GuardarAsync(ct);
        await AuditarAsync(empresa, id, antes, Mapear(evaluacion), ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }

    private async Task<(Tarea, int)> ContextoTareaAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, id, OperacionEmpresa.Leer, ct);
        var inicial = await tareas.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var campania = await campanias.BloquearCampaniaAsync(inicial.CampaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, OperacionEmpresa.CorregirTarea, ct);
        var tarea = await tareas.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (tarea.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (!campania.Activo || !tarea.Activo || tarea.Estado != "Realizada" || !tarea.EventoOrigenId.HasValue || !tarea.Ejecuciones.Any(e => e.Activo))
            throw new ConflictoAccesoException("Evaluar requiere campaña activa y tarea activa Realizada, con evento de origen y alguna jornada activa.");
        return (tarea, empresa);
    }

    private async Task<(EvaluacionTarea, Tarea, int)> ContextoEvaluacionAsync(int id, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Evaluacion, id, OperacionEmpresa.Leer, ct);
        var inicial = await repository.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var (tarea, empresa) = await ContextoTareaAsync(inicial.TareaId, ct);
        var evaluacion = await repository.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (evaluacion.TareaId != tarea.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (!evaluacion.Activo) throw new ConflictoAccesoException("La evaluación ya está inactiva.");
        return (evaluacion, tarea, empresa);
    }

    private static void ValidarFecha(DatosEvaluacionDto dto, Tarea tarea)
    {
        var ultimaJornada = tarea.Ejecuciones.Where(e => e.Activo).Max(e => e.FechaHoraRealizacion);
        if (FechasAgricolas.NormalizarUtc(dto.FechaHoraEvaluacion!.Value) < ultimaJornada)
            throw new ValidationException(new ValidationResult("La evaluación no puede preceder a la última jornada activa.", [nameof(dto.FechaHoraEvaluacion)]), null, null);
    }
    private static void Aplicar(EvaluacionTarea evaluacion, DatosEvaluacionDto dto)
    {
        evaluacion.FechaHoraEvaluacion = FechasAgricolas.NormalizarUtc(dto.FechaHoraEvaluacion!.Value);
        evaluacion.Resultado = dto.Resultado;
        evaluacion.Observaciones = dto.Observaciones;
    }
    private Task AuditarAsync(int empresa, int id, EvaluacionDto? antes, EvaluacionDto despues, CancellationToken ct) =>
        auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "EvaluacionTarea", id, antes, despues, ct);
    private static EvaluacionDto Mapear(EvaluacionTarea evaluacion) => new(evaluacion.Id, evaluacion.TareaId, evaluacion.EvaluadaPorId,
        new DateTimeOffset(DateTime.SpecifyKind(evaluacion.FechaHoraEvaluacion, DateTimeKind.Utc)), evaluacion.Resultado, evaluacion.Observaciones, evaluacion.Activo);
}
