namespace ApiObligatorio.DTOs.Campania;

public sealed record CampaniaCultivoDto(
    int Id, int CampaniaId, int CultivoId, string Estado, DateOnly? FechaFin,
    string? Observaciones, bool Activo);

