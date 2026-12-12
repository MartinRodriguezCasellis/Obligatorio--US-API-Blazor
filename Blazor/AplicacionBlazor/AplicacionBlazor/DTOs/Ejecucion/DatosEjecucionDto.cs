using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AplicacionBlazor.DTOs.Ejecucion;

public abstract class DatosEjecucionDto : IValidatableObject
{
    [Required(ErrorMessage = "La fecha y hora del trabajo son obligatorias.")]
    public DateTimeOffset? FechaHoraRealizacion { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Elegí una persona disponible o dejá el campo vacío.")] public int? RealizadaPorId { get; set; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true, ErrorMessage = "La superficie debe estar entre 0,0001 y 99999999,9999 ha.")]
    public decimal? SuperficieTrabajadaHa { get; set; }
    public string? Observaciones { get; set; }
    public virtual IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (FechaHoraRealizacion is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new("La fecha UTC debe corresponder al año 1000 o posterior.", [nameof(FechaHoraRealizacion)]);
        if (SuperficieTrabajadaHa is { } ha && decimal.Round(ha, 4) != ha)
            yield return new("La superficie admite hasta 4 decimales.", [nameof(SuperficieTrabajadaHa)]);
        if (Observaciones is { } texto && Encoding.UTF8.GetByteCount(texto) > 65535)
            yield return new("Las observaciones no pueden superar los 65535 bytes en UTF-8.", [nameof(Observaciones)]);
    }
}
