using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public interface IEvaluacionRepository
{
    Task<EvaluacionTarea?> ObtenerAsync(int id, CancellationToken ct);
    Task<EvaluacionTarea?> BloquearAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<EvaluacionTarea>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct);
    void Agregar(EvaluacionTarea evaluacion);
    Task GuardarAsync(CancellationToken ct);
}
