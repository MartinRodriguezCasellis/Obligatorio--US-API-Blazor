using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Evaluacion;

public abstract record DatosEvaluacionDto : IValidatableObject
{
    [Required, JsonConverter(typeof(FechaConOffsetConverter))]
    public DateTimeOffset? FechaHoraEvaluacion { get; init; }
    [Required, StringLength(20), RegularExpression("^(Resuelto|Parcial|NoResuelto|NoConcluyente)$")]
    public string Resultado { get; init; } = null!;
    [TextUtf8] public string? Observaciones { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaHoraEvaluacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new ValidationResult("La fecha UTC debe estar dentro del rango DATETIME de MySQL.", [nameof(FechaHoraEvaluacion)]);
    }
}
