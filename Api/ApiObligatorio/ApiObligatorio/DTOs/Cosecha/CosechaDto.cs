using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Cosecha;

public sealed record CosechaDto(int TareaId, int CampaniaCultivoId, decimal ProduccionKg, decimal SuperficieCosechadaHa, string Destino);

public sealed record PrepararCosechaDto
{
    [Range(1, int.MaxValue)] public int CampaniaCultivoId { get; init; }
    [JsonRequired, Range(typeof(decimal), "0", "99999999999.999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(3)]
    public decimal ProduccionKg { get; init; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(4)]
    public decimal SuperficieCosechadaHa { get; init; }
    [Required, StringLength(15), RegularExpression("^(Grano|Silo|Fardo|Otro)$")]
    public string Destino { get; init; } = null!;
}

public sealed record FinalizarCosechaDto
{
    [TextUtf8] public string? Observaciones { get; init; }
}

public sealed record PerderCultivoDto : IValidatableObject
{
    [Required] public DateOnly? FechaFin { get; init; }
    [Required, TextUtf8] public string Observaciones { get; init; } = null!;
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaFin is { Year: < 1000 })
            yield return new ValidationResult("FechaFin debe estar entre 1000-01-01 y 9999-12-31.", [nameof(FechaFin)]);
    }
}
