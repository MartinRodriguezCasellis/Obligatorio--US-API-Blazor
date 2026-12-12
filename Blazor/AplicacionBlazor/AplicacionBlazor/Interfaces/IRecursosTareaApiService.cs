using AplicacionBlazor.DTOs.RecursosTarea;

namespace AplicacionBlazor.Interfaces;

public interface IRecursosTareaApiService
{
    Task<IReadOnlyList<TareaInsumoDto>> ListarInsumosAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task<IReadOnlyList<TareaMaquinariaDto>> ListarMaquinariasAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task<TareaInsumoDto> ObtenerInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, CancellationToken ct = default);
    Task<TareaMaquinariaDto> ObtenerMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default);
    Task EstablecerInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, ActualizarTareaInsumoDto dto, CancellationToken ct = default);
    Task EstablecerMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default);
    Task InactivarInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, CancellationToken ct = default);
    Task InactivarMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default);
}
