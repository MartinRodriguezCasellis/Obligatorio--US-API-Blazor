using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Maquinaria;

public sealed record CrearMaquinariaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; init; }

    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El campo nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [StringLength(80, ErrorMessage = "El campo identificación no puede superar los 80 caracteres.")]
    public string? Identificacion { get; init; }
}
