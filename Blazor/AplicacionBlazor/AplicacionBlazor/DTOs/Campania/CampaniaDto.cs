namespace AplicacionBlazor.DTOs.Campania;

public sealed record CampaniaDto(int Id, int PotreroId, DateOnly FechaInicio, DateOnly? FechaFin,
    bool Activo, IReadOnlyList<CampaniaCultivoDto> Cultivos);

public sealed record CampaniaCultivoDto(int Id, int CampaniaId, int CultivoId, string Estado,
    DateOnly? FechaFin, string? Observaciones, bool Activo);
