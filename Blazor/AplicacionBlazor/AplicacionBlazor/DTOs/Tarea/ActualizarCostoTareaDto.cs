using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AplicacionBlazor.DTOs.Tarea;

public sealed class ActualizarCostoTareaDto : IValidatableObject
{
    [JsonRequired]
    [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El costo debe estar entre $ 0 y $ 999999999999,99 UYU.")]
    public decimal? CostoTotal { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (CostoTotal is { } costo && decimal.Round(costo, 2) != costo)
            yield return new("El costo admite hasta 2 decimales.", [nameof(CostoTotal)]);
    }
}
