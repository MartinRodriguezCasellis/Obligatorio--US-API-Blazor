using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.RecursosTarea;
namespace ApiObligatorio.DTOs.Ejecucion;
public sealed record CrearEjecucionDto : DatosEjecucionDto
{
    [Range(1, int.MaxValue)] public int TareaId { get; init; }
    public Guid? ClaveCliente { get; init; }
    public IReadOnlyList<InsumoUtilizadoDto?>? InsumosUtilizados { get; init; }
    public IReadOnlyList<int>? MaquinariaUtilizadaIds { get; init; }
}
