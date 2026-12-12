using ApiObligatorio.DTOs.Potrero;

namespace ApiObligatorio.Interfaces;

public interface IPotreroService
{
    Task<IReadOnlyList<PotreroDto>> ListarAsync(int establecimientoId, CancellationToken cancellationToken);
    Task<PotreroDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<PotreroDto?> CrearAsync(CrearPotreroDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarPotreroDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
