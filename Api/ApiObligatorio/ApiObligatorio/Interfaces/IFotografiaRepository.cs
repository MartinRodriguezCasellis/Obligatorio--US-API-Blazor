using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public interface IFotografiaRepository
{
    Task<Fotografia?> ObtenerAsync(int id, CancellationToken ct);
    Task<Fotografia?> BloquearAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Fotografia>> ListarAsync(int empresaId, int? eventoId, int? ejecucionTareaId, bool incluirInactivas, CancellationToken ct);
    Task<Fotografia?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct);
    void Agregar(Fotografia fotografia);
    Task GuardarAsync(CancellationToken ct);
}
