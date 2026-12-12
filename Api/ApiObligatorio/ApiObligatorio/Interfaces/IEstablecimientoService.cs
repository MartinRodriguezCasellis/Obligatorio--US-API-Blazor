using ApiObligatorio.DTOs.Establecimiento;

namespace ApiObligatorio.Interfaces;

public interface IEstablecimientoService
{
    Task<IReadOnlyList<EstablecimientoDto>> ListarAsync(int empresaId, CancellationToken cancellationToken);
    Task<EstablecimientoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<EstablecimientoDto?> CrearAsync(CrearEstablecimientoDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarEstablecimientoDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
