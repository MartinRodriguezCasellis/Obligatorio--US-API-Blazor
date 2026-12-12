namespace AplicacionBlazor.DTOs.Fotografia;

public sealed record FotografiaDto(int Id, int? EventoId, int? EjecucionTareaId, int TomadaPorId,
    DateTimeOffset FechaHoraToma, decimal Latitud, decimal Longitud, string ClaveArchivo, bool Activo,
    string UrlArchivo);
