using AplicacionBlazor.DTOs.Contratista;
namespace AplicacionBlazor.Interfaces;

public interface IContratistasApiService
{
    Task<IReadOnlyList<ContratistaDto>> ListarAsync(int empresaId, CancellationToken ct = default);
    Task<ContratistaDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default);
    Task<ContratistaDto> CrearAsync(int empresaId, CrearContratistaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int id, ActualizarContratistaDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default);
}
