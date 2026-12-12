using AplicacionBlazor.DTOs.Potrero;

namespace AplicacionBlazor.Interfaces;

public interface IPotrerosApiService
{
    Task<IReadOnlyList<PotreroDto>> ListarAsync(int empresaId, int establecimientoId, CancellationToken ct = default);
    Task<PotreroDto> ObtenerAsync(int empresaId, int establecimientoId, int id, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int establecimientoId, int id, CancellationToken ct = default);
    Task<PotreroDto> CrearAsync(int empresaId, CrearPotreroDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int establecimientoId, int id, ActualizarPotreroDto dto, CancellationToken ct = default);
}
