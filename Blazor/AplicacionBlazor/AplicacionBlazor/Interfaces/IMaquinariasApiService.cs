using AplicacionBlazor.DTOs.Maquinaria;
namespace AplicacionBlazor.Interfaces;

public interface IMaquinariasApiService
{
    Task<IReadOnlyList<MaquinariaDto>> ListarAsync(int empresaId, CancellationToken ct = default);
    Task<MaquinariaDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default);
    Task<MaquinariaDto> CrearAsync(int empresaId, CrearMaquinariaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresaId, int id, ActualizarMaquinariaDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default);
}
