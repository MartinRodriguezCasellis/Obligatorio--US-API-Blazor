using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AplicacionBlazor.DTOs.Tarea;

public sealed class CancelarTareaDto : IValidatableObject
{
    [Required(ErrorMessage = "El motivo de cancelación es obligatorio.")]
    public string Motivo { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Motivo is not null && Encoding.UTF8.GetByteCount(Motivo) > 65535)
            yield return new("El motivo no puede superar los 65535 bytes en UTF-8.", [nameof(Motivo)]);
    }
}
