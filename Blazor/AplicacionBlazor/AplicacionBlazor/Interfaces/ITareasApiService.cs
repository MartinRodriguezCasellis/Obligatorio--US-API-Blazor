using AplicacionBlazor.DTOs.Tarea;

namespace AplicacionBlazor.Interfaces;

public interface ITareasApiService
{
    Task<IReadOnlyList<TareaDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int? evento = null, CancellationToken ct = default);
    Task<TareaDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default);
    Task<TareaDto> CrearAsync(int empresa, int establecimiento, int potrero, CrearTareaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int id, ActualizarTareaDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default);
    Task EstablecerCostoAsync(int empresa, int establecimiento, int potrero, int campania, int id, ActualizarCostoTareaDto dto, CancellationToken ct = default);
    Task FinalizarAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default);
    Task CancelarAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancelarTareaDto dto, CancellationToken ct = default);
}
