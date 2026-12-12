using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Insumo;

public sealed record ActualizarInsumoDto
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El campo nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "El campo unidad de medida es obligatorio.")]
    [StringLength(20, ErrorMessage = "El campo unidad de medida no puede superar los 20 caracteres.")]
    public string UnidadMedida { get; init; } = string.Empty;
}
