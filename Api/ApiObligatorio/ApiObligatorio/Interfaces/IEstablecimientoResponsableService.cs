using ApiObligatorio.DTOs.Responsable;
namespace ApiObligatorio.Interfaces;

public interface IEstablecimientoResponsableService
{
    Task<IReadOnlyList<ResponsableDto>> ListarAsync(int establecimientoId, CancellationToken ct);
    Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int establecimientoId, CancellationToken ct);
    Task<AsignacionResponsableDto> AsignarAsync(int establecimientoId, AsignarResponsableDto dto, CancellationToken ct);
    Task RetirarAsync(int establecimientoId, int usuarioId, CancellationToken ct);
}
