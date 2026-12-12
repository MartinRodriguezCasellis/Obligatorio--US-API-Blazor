using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AplicacionBlazor.DTOs.Evaluacion;

public abstract class DatosEvaluacionDto : IValidatableObject
{
    [Required(ErrorMessage = "La fecha y hora de evaluación son obligatorias.")]
    public DateTimeOffset? FechaHoraEvaluacion { get; set; }
    [Required(ErrorMessage = "Elegí un resultado."), StringLength(20), RegularExpression("^(Resuelto|Parcial|NoResuelto|NoConcluyente)$", ErrorMessage = "Elegí un resultado permitido.")]
    public string Resultado { get; set; } = "";
    public string? Observaciones { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (FechaHoraEvaluacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new("La fecha UTC debe corresponder al año 1000 o posterior.", [nameof(FechaHoraEvaluacion)]);
        if (Observaciones is { } texto && Encoding.UTF8.GetByteCount(texto) > 65535)
            yield return new("Las observaciones no pueden superar los 65535 bytes en UTF-8.", [nameof(Observaciones)]);
    }
}
