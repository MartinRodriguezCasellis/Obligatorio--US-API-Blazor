using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.DTOs.Evento;
public sealed record CrearEventoDto : DatosEventoDto
{
    [Range(1, int.MaxValue)] public int CampaniaId { get; init; }
    public Guid? ClaveCliente { get; init; }
}
