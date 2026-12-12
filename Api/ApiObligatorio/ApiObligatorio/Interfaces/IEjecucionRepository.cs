using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface IEjecucionRepository
{
    Task<IReadOnlyList<Usuario>> ListarEjecutoresDisponiblesAsync(int empresaId, int? soloUsuarioId, CancellationToken ct);
    Task<EjecucionTarea?> ObtenerAsync(int id, CancellationToken ct);
    Task<EjecucionTarea?> BloquearAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<EjecucionTarea>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct);
    Task<Usuario?> BloquearEjecutorAsync(int id, CancellationToken ct);
    Task<bool> TieneAccesoEjecutorAsync(int usuarioId, int empresaId, CancellationToken ct);
    Task<bool> TieneEfectosPosterioresAsync(int tareaId, CancellationToken ct);
    Task<bool> TieneRecursosActivosAsync(int tareaId, CancellationToken ct);
    Task<int> ContarActivasAsync(int tareaId, CancellationToken ct);
    Task<EjecucionTarea?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct);
    void Agregar(EjecucionTarea ejecucion);
    Task GuardarAsync(CancellationToken ct);
}
