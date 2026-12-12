using ApiObligatorio.Models;
using ApiObligatorio.DTOs.RecursosTarea;
namespace ApiObligatorio.Interfaces;
public interface IAuditoriaService
{
    Task AltaUsuarioAsync(Usuario usuario, int actorId, bool bootstrap, CancellationToken ct);
    Task AsignacionAsync(UsuarioRol asignacion, int actorId, bool? anterior, bool bootstrap, CancellationToken ct);
    Task CredencialActualizadaAsync(int usuarioId, CancellationToken ct);
    Task CredencialRestablecidaAsync(int usuarioId, int actorId, CancellationToken ct);
    Task CambioResponsableAsync(int actorId, int empresaId, int establecimientoId, ApiObligatorio.DTOs.Responsable.ResponsableDto? antes, ApiObligatorio.DTOs.Responsable.ResponsableDto despues, CancellationToken ct);
    Task CambioNegocioAsync(int actorId, int? empresaId, string entidad, int id, object? antes, object despues, CancellationToken ct);
    Task CambioInsumoAsync(int actorId, int empresaId, TareaInsumoDto? antes, TareaInsumoDto despues, CancellationToken ct);
    Task CambioMaquinariaAsync(int actorId, int empresaId, TareaMaquinariaDto? antes, TareaMaquinariaDto despues, CancellationToken ct);
    Task CambioCosechaAsync(int actorId, int empresaId, ApiObligatorio.DTOs.Cosecha.CosechaDto? antes, ApiObligatorio.DTOs.Cosecha.CosechaDto despues, CancellationToken ct);
}

