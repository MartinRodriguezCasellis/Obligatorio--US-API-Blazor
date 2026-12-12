namespace ApiObligatorio.DTOs.Establecimiento;

public sealed record EstablecimientoDto(
    int Id,
    int EmpresaId,
    string Nombre,
    string Ubicacion,
    decimal? Latitud,
    decimal? Longitud,
    decimal SuperficieHa,
    bool Activo);
