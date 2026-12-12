using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Establecimiento;

public sealed class CrearEstablecimientoDto : DatosEstablecimientoDto
{
    [Range(1, int.MaxValue)] public int EmpresaId { get; set; }
}
