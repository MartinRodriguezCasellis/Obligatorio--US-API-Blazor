using ApiObligatorio.DTOs.Evento;
namespace ApiObligatorio.Interfaces;
public interface IEventoService
{
    Task<EventoDto> CrearAsync(CrearEventoDto dto, CancellationToken ct);
    Task<IReadOnlyList<EventoDto>> ListarAsync(int empresaId, int? campaniaId, CancellationToken ct);
    Task<EventoDto?> ObtenerAsync(int id, CancellationToken ct);
    Task<bool> ActualizarAsync(int id, ActualizarEventoDto dto, CancellationToken ct);
    Task<bool> DarDeBajaAsync(int id, CancellationToken ct);
}
