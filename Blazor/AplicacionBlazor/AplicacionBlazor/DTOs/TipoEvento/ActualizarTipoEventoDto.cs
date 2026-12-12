using System.ComponentModel.DataAnnotations;
using AplicacionBlazor.DTOs.Catalogos;

namespace AplicacionBlazor.DTOs.TipoEvento;

public sealed class ActualizarTipoEventoDto : DatosNombreCatalogoDto
{
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public override string Nombre { get; set; } = "";
}
