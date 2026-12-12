using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.TipoEvento;

public sealed class CorregirCategoriaTipoEventoDto
{
    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(20)]
    [AllowedValues("Maleza", "Plaga", "Enfermedad", "Climatico", "Otro", ErrorMessage = "La categoría debe ser Maleza, Plaga, Enfermedad, Climatico u Otro.")]
    public string Categoria { get; set; } = "";
}
