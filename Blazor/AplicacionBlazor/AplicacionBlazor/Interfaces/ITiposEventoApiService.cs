using AplicacionBlazor.DTOs.TipoEvento;

namespace AplicacionBlazor.Interfaces;

public interface ITiposEventoApiService
{
    Task<IReadOnlyList<TipoEventoDto>> ListarAsync(CancellationToken ct = default);
    Task<TipoEventoDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<TipoEventoDto> CrearAsync(CrearTipoEventoDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarTipoEventoDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int id, CancellationToken ct = default);
    Task CorregirCategoriaAsync(int id, CorregirCategoriaTipoEventoDto dto, CancellationToken ct = default);
}
