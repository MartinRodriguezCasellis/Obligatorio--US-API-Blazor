using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Ejecucion;

public abstract record DatosEjecucionDto : IValidatableObject
{
    [Required, JsonConverter(typeof(FechaConOffsetConverter))] public DateTimeOffset? FechaHoraRealizacion { get; init; }
    [Range(1, int.MaxValue)] public int? RealizadaPorId { get; init; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(4)]
    public decimal? SuperficieTrabajadaHa { get; init; }
    [TextUtf8] public string? Observaciones { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaHoraRealizacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new ValidationResult("La fecha UTC debe estar dentro del rango DATETIME de MySQL.", [nameof(FechaHoraRealizacion)]);
    }
}
