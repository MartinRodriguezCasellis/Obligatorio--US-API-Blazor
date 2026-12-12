using AplicacionBlazor.DTOs.TipoTarea;

namespace AplicacionBlazor.Interfaces;

public interface ITiposTareaApiService
{
    Task<IReadOnlyList<TipoTareaDto>> ListarAsync(CancellationToken ct = default);
    Task<TipoTareaDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<TipoTareaDto> CrearAsync(CrearTipoTareaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarTipoTareaDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int id, CancellationToken ct = default);
}
