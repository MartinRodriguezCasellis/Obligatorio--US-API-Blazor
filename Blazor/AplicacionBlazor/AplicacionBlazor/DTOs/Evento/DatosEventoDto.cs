using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AplicacionBlazor.DTOs.Evento;

public abstract class DatosEventoDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un tipo de evento.")]
    public int TipoEventoId { get; set; }
    [Required(ErrorMessage = "La fecha y hora de ocurrencia son obligatorias.")]
    public DateTimeOffset? FechaHoraOcurrencia { get; set; }
    [Required(ErrorMessage = "La latitud es obligatoria.")]
    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    public decimal? Latitud { get; set; }
    [Required(ErrorMessage = "La longitud es obligatoria.")]
    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    public decimal? Longitud { get; set; }
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitud is { } latitud && decimal.Round(latitud, 6) != latitud)
            yield return new("La latitud admite hasta 6 decimales.", [nameof(Latitud)]);
        if (Longitud is { } longitud && decimal.Round(longitud, 6) != longitud)
            yield return new("La longitud admite hasta 6 decimales.", [nameof(Longitud)]);
        if (Descripcion is not null && Encoding.UTF8.GetByteCount(Descripcion) > 65535)
            yield return new("La descripción no puede superar los 65535 bytes en UTF-8.", [nameof(Descripcion)]);
        if (FechaHoraOcurrencia is { } fecha && fecha.UtcDateTime.Year < 1000)
            yield return new("La fecha UTC debe estar dentro del rango DATETIME de MySQL (año 1000 o posterior).", [nameof(FechaHoraOcurrencia)]);
    }
}
