using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Potrero;

public sealed class CrearPotreroDto : DatosPotreroDto
{
    [Range(1, int.MaxValue)]
    public int EstablecimientoId { get; set; }
}
