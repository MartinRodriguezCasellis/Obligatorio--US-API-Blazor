using ApiObligatorio.DTOs.Contratista;

namespace ApiObligatorio.Interfaces;

public interface IContratistaService
{
    Task<IReadOnlyList<ContratistaDto>> ListarAsync(int empresaId, CancellationToken cancellationToken);
    Task<ContratistaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<ContratistaDto?> CrearAsync(CrearContratistaDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarContratistaDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
