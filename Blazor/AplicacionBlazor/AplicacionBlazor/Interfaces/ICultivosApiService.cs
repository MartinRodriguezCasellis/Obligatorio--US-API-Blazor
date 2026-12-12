using AplicacionBlazor.DTOs.Cultivo;
namespace AplicacionBlazor.Interfaces;

public interface ICultivosApiService
{
    Task<IReadOnlyList<CultivoDto>> ListarAsync(CancellationToken ct = default);
    Task<CultivoDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<CultivoDto> CrearAsync(CrearCultivoDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarCultivoDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int id, CancellationToken ct = default);
}
