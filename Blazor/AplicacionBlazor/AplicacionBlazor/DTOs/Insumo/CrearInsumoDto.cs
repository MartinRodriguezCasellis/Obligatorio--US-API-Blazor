using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Insumo;

public sealed class CrearInsumoDto : ActualizarInsumoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; set; }
}
