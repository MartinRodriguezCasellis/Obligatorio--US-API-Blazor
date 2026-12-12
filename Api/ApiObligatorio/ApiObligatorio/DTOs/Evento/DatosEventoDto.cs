using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Evento;

public abstract record DatosEventoDto : IValidatableObject
{
    [Range(1, int.MaxValue)] public int TipoEventoId { get; init; }
    [Required, JsonConverter(typeof(FechaConOffsetConverter))]
    public DateTimeOffset? FechaHoraOcurrencia { get; init; }
    [Required, Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true), DecimalesMaximos(6)]
    public decimal? Latitud { get; init; }
    [Required, Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true), DecimalesMaximos(6)]
    public decimal? Longitud { get; init; }
    [Required, TextUtf8] public string Descripcion { get; init; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaHoraOcurrencia is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new ValidationResult("La fecha UTC debe estar dentro del rango DATETIME de MySQL.", [nameof(FechaHoraOcurrencia)]);
    }
}
