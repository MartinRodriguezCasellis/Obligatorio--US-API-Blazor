using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Establecimiento;

public abstract class DatosEstablecimientoDto : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "La ubicación es obligatoria."), StringLength(255, ErrorMessage = "La ubicación no puede superar los 255 caracteres.")]
    public string Ubicacion { get; set; } = "";
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La superficie debe estar entre 0.0001 y 99999999.9999 ha.")]
    public decimal SuperficieHa { get; set; }
    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    public decimal? Latitud { get; set; }
    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    public decimal? Longitud { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitud.HasValue != Longitud.HasValue)
            yield return new("Latitud y longitud deben informarse juntas o quedar ambas vacías.", [nameof(Latitud), nameof(Longitud)]);
        if (decimal.Round(SuperficieHa, 4) != SuperficieHa)
            yield return new("La superficie admite hasta 4 decimales.", [nameof(SuperficieHa)]);
        if (Latitud is { } latitud && decimal.Round(latitud, 6) != latitud)
            yield return new("La latitud admite hasta 6 decimales.", [nameof(Latitud)]);
        if (Longitud is { } longitud && decimal.Round(longitud, 6) != longitud)
            yield return new("La longitud admite hasta 6 decimales.", [nameof(Longitud)]);
    }
}
