namespace AplicacionBlazor.DTOs.Evaluacion;
public sealed record EvaluacionDto(int Id, int TareaId, int EvaluadaPorId, DateTimeOffset FechaHoraEvaluacion,
    string Resultado, string? Observaciones, bool Activo);
