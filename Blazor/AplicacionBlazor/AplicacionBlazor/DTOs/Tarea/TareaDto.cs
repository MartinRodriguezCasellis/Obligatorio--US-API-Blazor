namespace AplicacionBlazor.DTOs.Tarea;

public sealed record UbicacionTareaDto(decimal Latitud, decimal Longitud, string Origen);
public sealed record AvanceTareaDto(decimal SuperficieInformadaHa, decimal? SuperficieTotalHa, int JornadasActivas, int JornadasSinSuperficie);
public sealed record EvaluacionActualTareaDto(int Id, DateTimeOffset FechaHoraEvaluacion, string Resultado);
public sealed record TareaDto(int Id, int CampaniaId, int? EventoOrigenId, int TipoTareaId, string TipoTareaCodigo,
    int? ContratistaId, int CreadaPorId, DateTimeOffset FechaHoraCreacion, string Descripcion,
    decimal? Latitud, decimal? Longitud, decimal? SuperficieObjetivoHa, string Estado,
    int? CerradaPorId, DateTimeOffset? FechaHoraCierre, decimal? CostoTotal, bool Activo,
    UbicacionTareaDto UbicacionEfectiva, AvanceTareaDto Avance, EvaluacionActualTareaDto? EvaluacionActual = null);
