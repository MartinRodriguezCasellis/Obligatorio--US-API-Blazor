using System.ComponentModel.DataAnnotations;
using System.Text;
namespace AplicacionBlazor.DTOs.Cosecha;
public sealed class PerderCultivoDto : IValidatableObject
{
    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    public DateOnly? FechaFin { get; set; }
    [Required(ErrorMessage = "Explicá el motivo de la pérdida.")]
    public string Observaciones { get; set; } = "";
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (FechaFin is { Year: < 1000 }) yield return new("La fecha debe corresponder al año 1000 o posterior.", [nameof(FechaFin)]);
        if (Observaciones is { } texto && Encoding.UTF8.GetByteCount(texto) > 65535)
            yield return new("Las observaciones no pueden superar los 65535 bytes UTF-8.", [nameof(Observaciones)]);
    }
}
