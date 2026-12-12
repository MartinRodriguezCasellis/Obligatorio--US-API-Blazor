using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.TipoEvento;

public sealed record CrearTipoEventoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(20, ErrorMessage = "La categoría no puede superar los 20 caracteres.")]
    [AllowedValues("Maleza", "Plaga", "Enfermedad", "Climatico", "Otro",
        ErrorMessage = "La categoría debe ser Maleza, Plaga, Enfermedad, Climatico u Otro.")]
    public string Categoria { get; init; } = string.Empty;
}
