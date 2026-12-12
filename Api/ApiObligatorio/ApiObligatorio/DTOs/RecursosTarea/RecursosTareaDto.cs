using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.RecursosTarea;

public sealed record InsumoUtilizadoDto
{
    [Range(1, int.MaxValue)] public int InsumoId { get; init; }
    [Range(typeof(decimal), "0.001", "99999999999.999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(3)]
    public decimal Cantidad { get; init; }
}
public sealed record ActualizarTareaInsumoDto
{
    [Range(typeof(decimal), "0.001", "99999999999.999", ParseLimitsInInvariantCulture = true), DecimalesMaximos(3)]
    public decimal CantidadTotal { get; init; }
}
public sealed record ActualizarCostoTareaDto
{
    [JsonRequired, Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true), DecimalesMaximos(2)]
    public decimal? CostoTotal { get; init; }
}
public sealed record TareaInsumoDto(int TareaId, int InsumoId, decimal Cantidad, bool Activo, string Nombre, string UnidadMedida);
public sealed record TareaMaquinariaDto(int TareaId, int MaquinariaId, bool Activo, string Nombre, string? Identificacion);
