using System.ComponentModel.DataAnnotations;
using AplicacionBlazor.DTOs.Catalogos;

namespace AplicacionBlazor.DTOs.TipoTarea;

public sealed class CrearTipoTareaDto : DatosNombreCatalogoDto
{
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public override string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(40, ErrorMessage = "El código no puede superar los 40 caracteres.")]
    public string Codigo { get; set; } = "";
}
