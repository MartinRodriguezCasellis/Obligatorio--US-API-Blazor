using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Campania;

public sealed class CrearCampaniaDto : IValidatableObject
{
    [Range(1, int.MaxValue)] public int PotreroId { get; set; }
    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly? FechaInicio { get; set; }
    [Required, MinLength(1, ErrorMessage = "Seleccioná al menos un cultivo previsto.")]
    public List<int> CultivoIds { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaInicio is { Year: < 1000 }) yield return new("La fecha debe estar entre 1000-01-01 y 9999-12-31.", [nameof(FechaInicio)]);
        if (CultivoIds.Any(id => id <= 0)) yield return new("Los cultivos deben tener identificadores positivos.", [nameof(CultivoIds)]);
        if (CultivoIds.Distinct().Count() != CultivoIds.Count) yield return new("No se permiten cultivos repetidos.", [nameof(CultivoIds)]);
    }
}
