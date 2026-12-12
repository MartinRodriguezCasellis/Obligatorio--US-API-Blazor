using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.DTOs.Evaluacion;

public sealed record CrearEvaluacionDto : DatosEvaluacionDto
{
    [Range(1, int.MaxValue)] public int TareaId { get; init; }
}
