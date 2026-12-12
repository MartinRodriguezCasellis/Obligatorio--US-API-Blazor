using ApiObligatorio.DTOs.Responsable;
using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public interface IEstablecimientoResponsableRepository
{
    Task<Establecimiento?> ObtenerEstablecimientoAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ResponsableDto>> ListarAsync(int establecimientoId, int empresaId, CancellationToken ct);
    Task<ResponsableDto> ConsultarAsync(int establecimientoId, int empresaId, int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int empresaId, CancellationToken ct);
    Task<bool> EsElegibleAsync(int empresaId, int usuarioId, CancellationToken ct);
    Task<bool> BloquearUsuarioAsync(int usuarioId, CancellationToken ct);
    Task<EstablecimientoResponsable?> ObtenerAsignacionAsync(int establecimientoId, int usuarioId, CancellationToken ct);
    void Agregar(EstablecimientoResponsable responsable);
    Task GuardarAsync(CancellationToken ct);
}
