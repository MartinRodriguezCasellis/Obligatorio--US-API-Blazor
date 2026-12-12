namespace AplicacionBlazor.DTOs.Ejecucion;

public sealed record EjecucionDto(int Id, int TareaId, DateTimeOffset FechaHoraRealizacion,
    int? RealizadaPorId, int RegistradaPorId, decimal? SuperficieTrabajadaHa,
    string? Observaciones, bool Activo, int? ContratistaId);
