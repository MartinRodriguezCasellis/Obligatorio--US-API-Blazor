using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Validaciones;
namespace ApiObligatorio.DTOs.Tarea;

public sealed record CancelarTareaDto
{
    [Required, TextUtf8] public string Motivo { get; init; } = null!;
}
