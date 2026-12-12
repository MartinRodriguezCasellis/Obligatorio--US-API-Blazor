using AplicacionBlazor.DTOs.Evaluacion;
namespace AplicacionBlazor.Interfaces;
public interface IEvaluacionesApiService
{
    Task<IReadOnlyList<EvaluacionDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task<EvaluacionDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default);
    Task<EvaluacionDto> CrearAsync(int empresa, int establecimiento, int potrero, int campania, CrearEvaluacionDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, ActualizarEvaluacionDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default);
}
