using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Contratista;

public sealed class CrearContratistaDto : ActualizarContratistaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; set; }
}
