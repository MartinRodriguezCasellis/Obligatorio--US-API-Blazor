using ApiObligatorio.DTOs.RecursosTarea;
namespace ApiObligatorio.Interfaces;

public interface IRecursosTareaService
{
    Task<IReadOnlyList<TareaInsumoDto>> ListarInsumosAsync(int tareaId, CancellationToken ct);
    Task<TareaInsumoDto?> ObtenerInsumoAsync(int tareaId, int insumoId, CancellationToken ct);
    Task<(bool Creado, TareaInsumoDto Dto)> EstablecerInsumoAsync(int tareaId, int insumoId, ActualizarTareaInsumoDto dto, CancellationToken ct);
    Task InactivarInsumoAsync(int tareaId, int insumoId, CancellationToken ct);
    Task<IReadOnlyList<TareaMaquinariaDto>> ListarMaquinariasAsync(int tareaId, CancellationToken ct);
    Task<TareaMaquinariaDto?> ObtenerMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct);
    Task<(bool Creado, TareaMaquinariaDto Dto)> EstablecerMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct);
    Task InactivarMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct);
    Task EstablecerCostoAsync(int tareaId, ActualizarCostoTareaDto dto, CancellationToken ct);
    Task AcumularAsync(int tareaId, IReadOnlyList<InsumoUtilizadoDto?>? insumos, IReadOnlyList<int>? maquinarias, CancellationToken ct);
}
