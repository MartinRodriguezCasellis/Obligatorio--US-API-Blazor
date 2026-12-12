using ApiObligatorio.DTOs.Evaluacion;
namespace ApiObligatorio.Interfaces;

public interface IEvaluacionService
{
    Task<EvaluacionDto> CrearAsync(CrearEvaluacionDto dto, CancellationToken ct);
    Task<IReadOnlyList<EvaluacionDto>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct);
    Task<EvaluacionDto?> ObtenerAsync(int id, CancellationToken ct);
    Task<bool> ActualizarAsync(int id, ActualizarEvaluacionDto dto, CancellationToken ct);
    Task<bool> DarDeBajaAsync(int id, CancellationToken ct);
}
