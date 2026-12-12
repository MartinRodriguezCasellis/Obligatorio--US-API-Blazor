using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Campania;

public sealed record CrearCampaniaDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "PotreroId debe ser un identificador positivo.")]
    public int PotreroId { get; init; }

    [Required(ErrorMessage = "FechaInicio es obligatoria.")]
    public DateOnly? FechaInicio { get; init; }

    [Required(ErrorMessage = "Debe indicar al menos un cultivo previsto.")]
    [MinLength(1, ErrorMessage = "Debe indicar al menos un cultivo previsto.")]
    public IReadOnlyList<int>? CultivoIds { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaInicio is { Year: < 1000 })
            yield return new ValidationResult("FechaInicio debe estar entre 1000-01-01 y 9999-12-31.", [nameof(FechaInicio)]);
        if (CultivoIds is not null)
        {
            if (CultivoIds.Any(id => id <= 0))
                yield return new ValidationResult("Los identificadores de cultivos deben ser positivos.", [nameof(CultivoIds)]);
            if (CultivoIds.Distinct().Count() != CultivoIds.Count)
                yield return new ValidationResult("No se permiten cultivos repetidos en el alta.", [nameof(CultivoIds)]);
        }
    }
}

