using System.Text.Json;

namespace AplicacionBlazor.DTOs.Potrero;

public sealed record PotreroDto(
    int Id,
    int EstablecimientoId,
    string Nombre,
    JsonElement LimitesGeoJson,
    decimal SuperficieHa,
    bool Activo);
