using ApiObligatorio.DTOs.TipoEvento;

namespace ApiObligatorio.Interfaces;

public interface ITipoEventoService
{
    Task<IReadOnlyList<TipoEventoDto>> ListarAsync(CancellationToken cancellationToken);
    Task<TipoEventoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<TipoEventoDto> CrearAsync(CrearTipoEventoDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarTipoEventoDto dto, CancellationToken cancellationToken);
    Task<bool> CorregirCategoriaAsync(int id, CorregirCategoriaTipoEventoDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
