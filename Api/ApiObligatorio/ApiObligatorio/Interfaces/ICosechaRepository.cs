using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public interface ICosechaRepository
{
    Task<Cosecha?> ObtenerAsync(int tareaId, CancellationToken ct);
    Task<CampaniaCultivo?> ObtenerCultivoAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Cosecha>> ListarPorCultivoAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Tarea>> ListarTareasAsync(int campaniaId, CancellationToken ct);
    Task<IReadOnlyList<Evento>> ListarEventosAsync(int campaniaId, CancellationToken ct);
    void Agregar(Cosecha cosecha);
    Task GuardarAsync(CancellationToken ct);
}
