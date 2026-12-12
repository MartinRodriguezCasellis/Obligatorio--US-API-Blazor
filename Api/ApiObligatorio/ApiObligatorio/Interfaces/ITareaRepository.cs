using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface ITareaRepository
{
    Task<Tarea?> ObtenerAsync(int id, CancellationToken ct);
    Task<Tarea?> BloquearAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Tarea>> ListarAsync(int empresaId, int? campaniaId, int? eventoOrigenId, CancellationToken ct);
    Task<TipoTarea?> ObtenerTipoAsync(int id, CancellationToken ct);
    Task<Evento?> ObtenerEventoAsync(int id, CancellationToken ct);
    Task<Contratista?> ObtenerContratistaAsync(int id, CancellationToken ct);
    Task BloquearTipoAsync(int id, CancellationToken ct);
    Task<bool> TieneDependenciasAsync(int id, CancellationToken ct);
    Task<bool> TieneEfectosPosterioresAsync(int id, CancellationToken ct);
    void Agregar(Tarea tarea);
    Task GuardarAsync(CancellationToken ct);
}
