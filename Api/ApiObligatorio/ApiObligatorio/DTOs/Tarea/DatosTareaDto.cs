using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Tarea;

public abstract record DatosTareaDto : IValidatableObject
{
    [Range(1, int.MaxValue)] public int TipoTareaId { get; init; }
    [Range(1, int.MaxValue)] public int? EventoOrigenId { get; init; }
    [Range(1, int.MaxValue)] public int? ContratistaId { get; init; }
    [Required, TextUtf8] public string Descripcion { get; init; } = "";
    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true), DecimalesMaximos(6)]
    public decimal? Latitud { get; init; }
    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true), DecimalesMaximos(6)]
    public decimal? Longitud { get; init; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(4)]
    public decimal? SuperficieObjetivoHa { get; init; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitud.HasValue != Longitud.HasValue)
            yield return new ValidationResult("Latitud y longitud deben informarse juntas.", [nameof(Latitud), nameof(Longitud)]);
        else if (EventoOrigenId is null && !Latitud.HasValue)
            yield return new ValidationResult("Una tarea sin evento requiere ambas coordenadas propias.", [nameof(Latitud), nameof(Longitud)]);
    }
}
