using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Tarea;

public sealed class CrearTareaDto : DatosTareaDto
{
    [Range(1, int.MaxValue)] public int CampaniaId { get; set; }
    [Required(ErrorMessage = "La fecha y hora de creación son obligatorias.")]
    public DateTimeOffset? FechaHoraCreacion { get; set; }
    public override IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        foreach (var e in base.Validate(context)) yield return e;
        if (FechaHoraCreacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new("La fecha UTC debe corresponder al año 1000 o posterior.", [nameof(FechaHoraCreacion)]);
    }
}
