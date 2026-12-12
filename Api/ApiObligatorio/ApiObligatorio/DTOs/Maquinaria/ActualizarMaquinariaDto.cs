using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Maquinaria;

public sealed record ActualizarMaquinariaDto
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El campo nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [StringLength(80, ErrorMessage = "El campo identificación no puede superar los 80 caracteres.")]
    public string? Identificacion { get; init; }
}
