namespace AplicacionBlazor.DTOs.Evento;

public sealed record EventoDto(int Id, int CampaniaId, int TipoEventoId, int RegistradoPorId,
    DateTimeOffset FechaHoraOcurrencia, decimal Latitud, decimal Longitud, string Descripcion, bool Activo);
