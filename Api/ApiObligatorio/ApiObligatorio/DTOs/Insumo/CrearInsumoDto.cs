using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Insumo;

public sealed record CrearInsumoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; init; }

    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El campo nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "El campo unidad de medida es obligatorio.")]
    [StringLength(20, ErrorMessage = "El campo unidad de medida no puede superar los 20 caracteres.")]
    public string UnidadMedida { get; init; } = string.Empty;
}
