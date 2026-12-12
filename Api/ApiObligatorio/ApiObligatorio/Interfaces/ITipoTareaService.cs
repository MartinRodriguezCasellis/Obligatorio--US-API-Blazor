using ApiObligatorio.DTOs.TipoTarea;

namespace ApiObligatorio.Interfaces;

public interface ITipoTareaService
{
    Task<IReadOnlyList<TipoTareaDto>> ListarAsync(CancellationToken cancellationToken);
    Task<TipoTareaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<TipoTareaDto> CrearAsync(CrearTipoTareaDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarTipoTareaDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
