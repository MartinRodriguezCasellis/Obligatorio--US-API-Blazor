using AplicacionBlazor.DTOs.Responsable;

namespace AplicacionBlazor.Interfaces;

public interface IResponsablesApiService
{
    Task<IReadOnlyList<ResponsableDto>> ListarAsync(int empresaId, int establecimientoId, CancellationToken ct = default);
    Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int empresaId, int establecimientoId, CancellationToken ct = default);
    Task<AsignacionResponsableDto> AsignarAsync(int empresaId, int establecimientoId, AsignarResponsableDto dto, CancellationToken ct = default);
    Task RetirarAsync(int empresaId, int establecimientoId, int usuarioId, CancellationToken ct = default);
}
