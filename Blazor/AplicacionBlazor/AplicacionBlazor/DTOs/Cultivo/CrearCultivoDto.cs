using System.ComponentModel.DataAnnotations;
using AplicacionBlazor.DTOs.Catalogos;

namespace AplicacionBlazor.DTOs.Cultivo;

public sealed class CrearCultivoDto : DatosNombreCatalogoDto
{
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public override string Nombre { get; set; } = "";
}
