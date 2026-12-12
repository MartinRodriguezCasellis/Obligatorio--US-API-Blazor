using AplicacionBlazor.DTOs.Establecimiento;
namespace AplicacionBlazor.Interfaces;

public interface IEstablecimientosApiService
{
    Task<IReadOnlyList<EstablecimientoDto>> ListarAsync(int empresaId, CancellationToken ct = default);
    Task<EstablecimientoDto> CrearAsync(CrearEstablecimientoDto dto, CancellationToken ct = default);
    Task<EstablecimientoDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int id, ActualizarEstablecimientoDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default);
}
