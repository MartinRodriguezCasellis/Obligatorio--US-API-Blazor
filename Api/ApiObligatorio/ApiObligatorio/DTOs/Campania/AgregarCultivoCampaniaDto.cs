using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Campania;

public sealed record AgregarCultivoCampaniaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "CultivoId debe ser un identificador positivo.")]
    public int CultivoId { get; init; }
}

