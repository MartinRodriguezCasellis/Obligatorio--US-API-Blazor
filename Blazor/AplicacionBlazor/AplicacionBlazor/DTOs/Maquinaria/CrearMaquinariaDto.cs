using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Maquinaria;

public sealed class CrearMaquinariaDto : ActualizarMaquinariaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmpresaId debe ser un identificador positivo.")]
    public int EmpresaId { get; set; }
}
