using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Tarea;

public sealed record CrearTareaDto : DatosTareaDto
{
    [Range(1, int.MaxValue)] public int CampaniaId { get; init; }
    [Required, JsonConverter(typeof(FechaConOffsetConverter))]
    public DateTimeOffset? FechaHoraCreacion { get; init; }
    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var error in base.Validate(validationContext)) yield return error;
        if (FechaHoraCreacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new ValidationResult("La fecha UTC debe estar dentro del rango DATETIME de MySQL.", [nameof(FechaHoraCreacion)]);
    }
}
