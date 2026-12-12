using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Validaciones;

namespace ApiObligatorio.DTOs.Establecimiento;

public sealed record CrearEstablecimientoDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; init; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ubicación no puede superar los 255 caracteres.")]
    public string Ubicacion { get; init; } = string.Empty;

    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    [DecimalesMaximos(6)]
    public decimal? Latitud { get; init; }

    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    [DecimalesMaximos(6)]
    public decimal? Longitud { get; init; }

    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La superficie debe estar entre 0.0001 y 99999999.9999 hectáreas.")]
    [DecimalesMaximos(4)]
    public decimal SuperficieHa { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitud.HasValue != Longitud.HasValue)
        {
            yield return new ValidationResult(
                "Latitud y longitud deben informarse juntas o quedar ambas nulas.",
                [nameof(Latitud), nameof(Longitud)]);
        }
    }
}
