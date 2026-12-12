using ApiObligatorio.DTOs.Ejecucion;
namespace ApiObligatorio.Interfaces;
public interface IEjecucionService
{
    Task<IReadOnlyList<EjecutorDisponibleDto>> ListarEjecutoresDisponiblesAsync(int tareaId, CancellationToken ct);
    Task<EjecucionDto> CrearAsync(CrearEjecucionDto dto, CancellationToken ct);
    Task<IReadOnlyList<EjecucionDto>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct);
    Task<EjecucionDto?> ObtenerAsync(int id, CancellationToken ct);
    Task<bool> ActualizarAsync(int id, ActualizarEjecucionDto dto, CancellationToken ct);
    Task<bool> DarDeBajaAsync(int id, CancellationToken ct);
}
