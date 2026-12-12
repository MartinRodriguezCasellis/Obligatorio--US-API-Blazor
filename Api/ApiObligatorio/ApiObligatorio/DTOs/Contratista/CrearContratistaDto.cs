using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Contratista;

public sealed record CrearContratistaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; init; }

    [Required(ErrorMessage = "El campo nombre o razón social es obligatorio.")]
    [StringLength(150, ErrorMessage = "El campo nombre o razón social no puede superar los 150 caracteres.")]
    public string NombreORazonSocial { get; init; } = string.Empty;

    [StringLength(30, ErrorMessage = "El campo documento o RUT no puede superar los 30 caracteres.")]
    public string? DocumentoORut { get; init; }

    [StringLength(30, ErrorMessage = "El campo teléfono no puede superar los 30 caracteres.")]
    public string? Telefono { get; init; }
}
