using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Catalogos;

public abstract class DatosNombreCatalogoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public virtual string Nombre { get; set; } = "";
}
