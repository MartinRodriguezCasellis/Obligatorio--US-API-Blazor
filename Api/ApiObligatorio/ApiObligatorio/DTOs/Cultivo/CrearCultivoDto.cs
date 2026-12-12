using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Cultivo;

public sealed record CrearCultivoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; init; } = string.Empty;
}
