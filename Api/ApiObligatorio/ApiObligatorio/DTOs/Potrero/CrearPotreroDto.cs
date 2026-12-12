using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ApiObligatorio.DTOs.Validaciones;

namespace ApiObligatorio.DTOs.Potrero;

public sealed record CrearPotreroDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EstablecimientoId debe ser un identificador positivo.")]
    public int EstablecimientoId { get; init; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "Los límites GeoJSON son obligatorios.")]
    public JsonElement? LimitesGeoJson { get; init; }

    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La superficie debe estar entre 0.0001 y 99999999.9999 hectáreas.")]
    [DecimalesMaximos(4)]
    public decimal SuperficieHa { get; init; }
}
