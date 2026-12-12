using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.TipoTarea;

public sealed record CrearTipoTareaDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(40, ErrorMessage = "El código no puede superar los 40 caracteres.")]
    public string Codigo { get; init; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; init; } = string.Empty;
}
