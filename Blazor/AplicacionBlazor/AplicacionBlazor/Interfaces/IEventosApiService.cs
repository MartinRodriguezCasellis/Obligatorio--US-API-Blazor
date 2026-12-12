using AplicacionBlazor.DTOs.Evento;

namespace AplicacionBlazor.Interfaces;

public interface IEventosApiService
{
    Task<IReadOnlyList<EventoDto>> ListarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, CancellationToken ct = default);
    Task<EventoDto> ObtenerAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, CancellationToken ct = default);
    Task<EventoDto> CrearAsync(int empresaId, int establecimientoId, int potreroId, CrearEventoDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, ActualizarEventoDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, CancellationToken ct = default);
}
