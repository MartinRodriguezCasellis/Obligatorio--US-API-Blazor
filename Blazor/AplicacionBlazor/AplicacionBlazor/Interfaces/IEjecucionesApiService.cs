using AplicacionBlazor.DTOs.Ejecucion;

namespace AplicacionBlazor.Interfaces;

public interface IEjecucionesApiService
{
    Task<IReadOnlyList<EjecucionDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task<EjecucionDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default);
    Task<IReadOnlyList<EjecutorDisponibleDto>> ListarEjecutoresAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task<EjecucionDto> CrearAsync(int empresa, int establecimiento, int potrero, int campania, CrearEjecucionDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, ActualizarEjecucionDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default);
}
