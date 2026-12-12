using ApiObligatorio.DTOs.Tarea;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

internal static class TareasPresentacion
{
    public static TareaDto Mapear(Tarea t, TipoTarea tipo, Evento? evento)
    {
        var activas = t.Ejecuciones.Where(e => e.Activo).ToList();
        var sinSuperficie = activas.Count(e => !e.SuperficieTrabajadaHa.HasValue);
        var informada = activas.Sum(e => e.SuperficieTrabajadaHa ?? 0m);
        var evaluacion = t.Evaluaciones.Where(e => e.Activo).OrderByDescending(e => e.FechaHoraEvaluacion).ThenByDescending(e => e.Id).FirstOrDefault();
        return new(t.Id, t.CampaniaId, t.EventoOrigenId, t.TipoTareaId, tipo.Codigo,
            t.ContratistaId, t.CreadaPorId, Utc(t.FechaHoraCreacion), t.Descripcion, t.Latitud, t.Longitud, t.SuperficieObjetivoHa, t.Estado,
            t.CerradaPorId, t.FechaHoraCierre is { } fecha ? Utc(fecha) : null, t.CostoTotal, t.Activo,
            t.Latitud.HasValue ? new(t.Latitud.Value, t.Longitud!.Value, "Propia") : new(evento!.Latitud, evento.Longitud, "Evento"),
            new(informada, sinSuperficie == 0 ? informada : null, activas.Count, sinSuperficie),
            evaluacion is null ? null : new(evaluacion.Id, Utc(evaluacion.FechaHoraEvaluacion), evaluacion.Resultado));
    }
    private static DateTimeOffset Utc(DateTime fecha) => new(DateTime.SpecifyKind(fecha, DateTimeKind.Utc));
}
