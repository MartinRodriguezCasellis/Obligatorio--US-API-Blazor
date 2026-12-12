using ApiObligatorio.DTOs.Insumo;

namespace ApiObligatorio.Interfaces;

public interface IInsumoService
{
    Task<IReadOnlyList<InsumoDto>> ListarAsync(int empresaId, CancellationToken cancellationToken);
    Task<InsumoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<InsumoDto?> CrearAsync(CrearInsumoDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarInsumoDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
