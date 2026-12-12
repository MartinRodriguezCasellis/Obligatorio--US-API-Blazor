using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.RecursosTarea;

public sealed record TareaInsumoDto(int TareaId, int InsumoId, decimal Cantidad, bool Activo, string Nombre, string UnidadMedida);
public sealed record TareaMaquinariaDto(int TareaId, int MaquinariaId, bool Activo, string Nombre, string? Identificacion);

public sealed class InsumoUtilizadoDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un insumo de la empresa.")]
    public int InsumoId { get; set; }
    [Range(typeof(decimal), "0.001", "99999999999.999", ParseLimitsInInvariantCulture = true, ErrorMessage = "La cantidad debe estar entre 0,001 y 99999999999,999.")]
    public decimal Cantidad { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (decimal.Round(Cantidad, 3) != Cantidad)
            yield return new("La cantidad admite hasta 3 decimales.", [nameof(Cantidad)]);
    }
}

public sealed class ActualizarTareaInsumoDto : IValidatableObject
{
    [Range(typeof(decimal), "0.001", "99999999999.999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El total debe estar entre 0,001 y 99999999999,999.")]
    public decimal CantidadTotal { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (decimal.Round(CantidadTotal, 3) != CantidadTotal)
            yield return new("El total admite hasta 3 decimales.", [nameof(CantidadTotal)]);
    }
}
