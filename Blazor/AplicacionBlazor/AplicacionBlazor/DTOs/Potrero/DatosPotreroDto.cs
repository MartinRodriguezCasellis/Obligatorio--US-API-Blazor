using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace AplicacionBlazor.DTOs.Potrero;

public abstract class DatosPotreroDto : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Dibujá el polígono del potrero.")]
    public JsonElement? LimitesGeoJson { get; set; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La superficie debe estar entre 0.0001 y 99999999.9999 hectáreas.")]
    public decimal SuperficieHa { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(SuperficieHa, 4) != SuperficieHa)
            yield return new("La superficie admite hasta 4 decimales.", [nameof(SuperficieHa)]);
        if (LimitesGeoJson is { } geometria && (geometria.ValueKind != JsonValueKind.Object ||
            !geometria.TryGetProperty("type", out var tipo) || tipo.ValueKind != JsonValueKind.String || tipo.GetString() != "Polygon"))
            yield return new("Los límites deben ser una Geometry GeoJSON de tipo Polygon.", [nameof(LimitesGeoJson)]);
    }
}
