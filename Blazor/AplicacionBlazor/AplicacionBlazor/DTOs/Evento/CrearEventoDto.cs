using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Evento;

public sealed class CrearEventoDto : DatosEventoDto
{
    [Range(1, int.MaxValue)] public int CampaniaId { get; set; }
}
