using System.ComponentModel.DataAnnotations;
using AplicacionBlazor.DTOs.Catalogos;

namespace AplicacionBlazor.DTOs.TipoEvento;

public sealed class CrearTipoEventoDto : DatosNombreCatalogoDto
{
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public override string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(20)]
    [AllowedValues("Maleza", "Plaga", "Enfermedad", "Climatico", "Otro", ErrorMessage = "La categoría debe ser Maleza, Plaga, Enfermedad, Climatico u Otro.")]
    public string Categoria { get; set; } = "";
}
