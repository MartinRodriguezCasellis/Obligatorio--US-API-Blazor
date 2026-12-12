using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Empresa;

public sealed record ActualizarEmpresaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;
}
