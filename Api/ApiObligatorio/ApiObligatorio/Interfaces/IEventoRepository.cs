using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface IEventoRepository
{
    Task<Evento?> ObtenerAsync(int id, CancellationToken ct);
    Task<Evento?> BloquearAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Evento>> ListarAsync(int empresaId, int? campaniaId, CancellationToken ct);
    Task BloquearTipoAsync(int id, CancellationToken ct);
    Task<TipoEvento?> ObtenerTipoAsync(int id, CancellationToken ct);
    Task<bool> TieneTareasValidasAsync(int id, CancellationToken ct);
    Task<Evento?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct);
    void Agregar(Evento evento);
    Task GuardarAsync(CancellationToken ct);
}
