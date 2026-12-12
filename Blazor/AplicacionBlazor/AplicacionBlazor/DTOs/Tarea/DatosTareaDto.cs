using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AplicacionBlazor.DTOs.Tarea;

public abstract class DatosTareaDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un tipo de tarea.")]
    public int TipoTareaId { get; set; }
    [Range(1, int.MaxValue)] public int? EventoOrigenId { get; set; }
    [Range(1, int.MaxValue)] public int? ContratistaId { get; set; }
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = "";
    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true)] public decimal? Latitud { get; set; }
    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true)] public decimal? Longitud { get; set; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true)] public decimal? SuperficieObjetivoHa { get; set; }
    public virtual IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Latitud.HasValue != Longitud.HasValue)
            yield return new("Latitud y longitud deben informarse juntas.", [nameof(Latitud), nameof(Longitud)]);
        else if (EventoOrigenId is null && Latitud is null)
            yield return new("Una tarea sin evento requiere ambas coordenadas propias.", [nameof(Latitud), nameof(Longitud)]);
        if (Latitud is { } lat && decimal.Round(lat, 6) != lat) yield return new("La latitud admite hasta 6 decimales.", [nameof(Latitud)]);
        if (Longitud is { } lon && decimal.Round(lon, 6) != lon) yield return new("La longitud admite hasta 6 decimales.", [nameof(Longitud)]);
        if (SuperficieObjetivoHa is { } ha && decimal.Round(ha, 4) != ha) yield return new("La superficie admite hasta 4 decimales.", [nameof(SuperficieObjetivoHa)]);
        if (Descripcion is not null && Encoding.UTF8.GetByteCount(Descripcion) > 65535)
            yield return new("La descripción no puede superar los 65535 bytes en UTF-8.", [nameof(Descripcion)]);
    }
}
