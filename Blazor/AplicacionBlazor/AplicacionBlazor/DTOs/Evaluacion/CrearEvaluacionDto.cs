using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Evaluacion;
public sealed class CrearEvaluacionDto : DatosEvaluacionDto
{
    [Range(1, int.MaxValue)] public int TareaId { get; set; }
}
