using AplicacionBlazor.DTOs.Insumo;
namespace AplicacionBlazor.Interfaces;

public interface IInsumosApiService
{
    Task<IReadOnlyList<InsumoDto>> ListarAsync(int empresaId, CancellationToken ct = default);
    Task<InsumoDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default);
    Task<InsumoDto> CrearAsync(int empresaId, CrearInsumoDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int id, ActualizarInsumoDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default);
}
