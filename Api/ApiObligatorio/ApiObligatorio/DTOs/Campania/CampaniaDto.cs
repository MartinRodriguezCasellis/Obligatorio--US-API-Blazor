namespace ApiObligatorio.DTOs.Campania;

public sealed record CampaniaDto(
    int Id, int PotreroId, DateOnly FechaInicio, DateOnly? FechaFin, bool Activo,
    IReadOnlyList<CampaniaCultivoDto> Cultivos);

