using System.ComponentModel.DataAnnotations;
using System.Text;
namespace AplicacionBlazor.DTOs.Cosecha;
public sealed class FinalizarCosechaDto : IValidatableObject
{
    public string? Observaciones { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Observaciones is { } texto && Encoding.UTF8.GetByteCount(texto) > 65535)
            yield return new("Las observaciones no pueden superar los 65535 bytes UTF-8.", [nameof(Observaciones)]);
    }
}
