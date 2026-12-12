using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Campania;

public sealed class AgregarCultivoCampaniaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un cultivo previsto.")]
    public int CultivoId { get; set; }
}
