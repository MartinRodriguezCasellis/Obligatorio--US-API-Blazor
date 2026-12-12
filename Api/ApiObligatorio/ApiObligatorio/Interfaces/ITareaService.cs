using ApiObligatorio.DTOs.Tarea;
namespace ApiObligatorio.Interfaces;
public interface ITareaService
{
    Task<TareaDto> CrearAsync(CrearTareaDto dto, CancellationToken ct);
    Task<IReadOnlyList<TareaDto>> ListarAsync(int empresaId, int? campaniaId, int? eventoOrigenId, CancellationToken ct);
    Task<TareaDto?> ObtenerAsync(int id, CancellationToken ct);
    Task<bool> ActualizarAsync(int id, ActualizarTareaDto dto, CancellationToken ct);
    Task<bool> DarDeBajaAsync(int id, CancellationToken ct);
    Task FinalizarAsync(int id, CancellationToken ct);
    Task CancelarAsync(int id, CancelarTareaDto dto, CancellationToken ct);
}
