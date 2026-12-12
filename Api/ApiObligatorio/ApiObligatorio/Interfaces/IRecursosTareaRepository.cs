using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public interface IRecursosTareaRepository
{
    bool TieneTransaccion { get; }
    Task<Insumo?> ObtenerInsumoAsync(int id, CancellationToken ct);
    Task<Maquinaria?> ObtenerMaquinariaAsync(int id, CancellationToken ct);
    Task<TareaInsumo?> ObtenerUsoInsumoAsync(int tareaId, int insumoId, CancellationToken ct);
    Task<TareaMaquinaria?> ObtenerUsoMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct);
    Task<IReadOnlyList<TareaInsumo>> ListarInsumosAsync(int tareaId, int empresaId, CancellationToken ct);
    Task<IReadOnlyList<TareaMaquinaria>> ListarMaquinariasAsync(int tareaId, int empresaId, CancellationToken ct);
    void Agregar(TareaInsumo uso);
    void Agregar(TareaMaquinaria uso);
    Task GuardarAsync(CancellationToken ct);
}
