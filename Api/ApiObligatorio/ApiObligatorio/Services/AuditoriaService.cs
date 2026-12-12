using System.Text.Json;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.DTOs.Empresa;
using ApiObligatorio.DTOs.Establecimiento;
using ApiObligatorio.DTOs.Potrero;
using ApiObligatorio.DTOs.Cultivo;
using ApiObligatorio.DTOs.TipoEvento;
using ApiObligatorio.DTOs.TipoTarea;
using ApiObligatorio.DTOs.Contratista;
using ApiObligatorio.DTOs.Insumo;
using ApiObligatorio.DTOs.Maquinaria;
using ApiObligatorio.DTOs.Campania;
using ApiObligatorio.DTOs.Evento;
using ApiObligatorio.DTOs.Tarea;
using ApiObligatorio.DTOs.Ejecucion;
using ApiObligatorio.DTOs.RecursosTarea;
using ApiObligatorio.DTOs.Cosecha;
namespace ApiObligatorio.Services;
public sealed class AuditoriaService(IAuditoriaRepository repository, TimeProvider reloj) : IAuditoriaService
{
    public Task CambioNegocioAsync(int actorId, int? empresaId, string entidad, int id, object? antes, object despues, CancellationToken ct)
        => CambioConClaveAsync(actorId, empresaId, entidad, new { Id = id }, antes, despues, ct);
    public Task CambioInsumoAsync(int actorId, int empresaId, TareaInsumoDto? antes, TareaInsumoDto despues, CancellationToken ct) =>
        CambioConClaveAsync(actorId, empresaId, "TareaInsumo", new { despues.TareaId, despues.InsumoId }, antes, despues, ct);
    public Task CambioMaquinariaAsync(int actorId, int empresaId, TareaMaquinariaDto? antes, TareaMaquinariaDto despues, CancellationToken ct) =>
        CambioConClaveAsync(actorId, empresaId, "TareaMaquinaria", new { despues.TareaId, despues.MaquinariaId }, antes, despues, ct);
    public Task CambioResponsableAsync(int actorId, int empresaId, int establecimientoId, ApiObligatorio.DTOs.Responsable.ResponsableDto? antes, ApiObligatorio.DTOs.Responsable.ResponsableDto despues, CancellationToken ct) =>
        CambioConClaveAsync(actorId, empresaId, "EstablecimientoResponsable", new { EstablecimientoId = establecimientoId, despues.UsuarioId }, antes, despues, ct);
    private Task CambioConClaveAsync(int actorId, int? empresaId, string entidad, object clave, object? antes, object despues, CancellationToken ct)
    {
        var inicial = antes is null ? (JsonElement?)null : SnapshotPublico(antes);
        var final = SnapshotPublico(despues);
        if (inicial.HasValue && JsonElement.DeepEquals(inicial.Value, final)) return Task.CompletedTask;
        var accion = inicial is null ? "Alta" :
            inicial.Value.TryGetProperty("Activo", out var activo) && activo.GetBoolean() && !final.GetProperty("Activo").GetBoolean() ? "Inactivacion" :
            inicial.Value.TryGetProperty("Activo", out activo) && !activo.GetBoolean() && final.GetProperty("Activo").GetBoolean() ? "Reactivacion" : "Modificacion";
        return RegistrarClave(actorId, empresaId, entidad, clave, accion, new { antes = inicial, despues = final }, ct);
    }
    private static JsonElement SnapshotPublico(object dto) => JsonSerializer.SerializeToElement(dto switch
    {
        ApiObligatorio.DTOs.Responsable.ResponsableDto r => new { r.UsuarioId, r.Activo },
        EmpresaDto e => (object)e,
        EstablecimientoDto e => e,
        PotreroDto e => e,
        CultivoDto e => e,
        TipoEventoDto e => e,
        TipoTareaDto e => e,
        ContratistaDto e => e,
        InsumoDto e => e,
        MaquinariaDto e => e,
        CampaniaDto e => new { e.Id, e.PotreroId, e.FechaInicio, e.FechaFin, e.Activo },
        CampaniaCultivoDto e => e,
        EventoDto e => e,
        TareaDto t => new { t.Id, t.CampaniaId, t.EventoOrigenId, t.TipoTareaId, t.ContratistaId, t.CreadaPorId, t.FechaHoraCreacion,
            t.Descripcion, t.Latitud, t.Longitud, t.SuperficieObjetivoHa, t.Estado, t.CerradaPorId, t.FechaHoraCierre, t.CostoTotal, t.Activo },
        EjecucionDto e => new { e.Id, e.TareaId, e.FechaHoraRealizacion, e.RealizadaPorId, e.RegistradaPorId, e.SuperficieTrabajadaHa, e.Observaciones, e.Activo },
        TareaInsumoDto i => new { i.TareaId, i.InsumoId, i.Cantidad, i.Activo },
        TareaMaquinariaDto m => new { m.TareaId, m.MaquinariaId, m.Activo },
        CosechaDto c => c,
        ApiObligatorio.DTOs.Evaluacion.EvaluacionDto e => e,
        ApiObligatorio.DTOs.Fotografia.FotografiaDto f => new { f.Id, f.EventoId, f.EjecucionTareaId, f.TomadaPorId,
            f.FechaHoraToma, f.Latitud, f.Longitud, f.ClaveArchivo, f.Activo },
        _ => throw new ArgumentException("Solo se auditan snapshots públicos de los módulos de negocio autorizados.", nameof(dto))
    });
    public Task CambioCosechaAsync(int actorId, int empresaId, CosechaDto? antes, CosechaDto despues, CancellationToken ct) =>
        CambioConClaveAsync(actorId, empresaId, "Cosecha", new { despues.TareaId }, antes, despues, ct);
    public Task AltaUsuarioAsync(Usuario u, int actorId, bool bootstrap, CancellationToken ct) =>
        Registrar(actorId, null, "Usuario", u.Id, "Alta",
            new { origen = bootstrap ? "BootstrapLocal" : "HttpAutenticado", despues = new { u.Id, u.NombreCompleto, u.Email, u.Activo } }, ct);
    public Task AsignacionAsync(UsuarioRol a, int actorId, bool? anterior, bool bootstrap, CancellationToken ct) =>
        Registrar(actorId, a.EmpresaId, "UsuarioRol", a.Id, anterior is null ? "Alta" : a.Activo ? "Reactivacion" : "Inactivacion",
            new { origen = bootstrap ? "BootstrapLocal" : "HttpAutenticado",
                antes = anterior is null ? null : new { Activo = anterior.Value },
                despues = new { a.Id, a.UsuarioId, a.EmpresaId, a.RolId, a.Activo } }, ct);
    public Task CredencialActualizadaAsync(int id, CancellationToken ct) =>
        Registrar(id, null, "Usuario", id, "Modificacion", new { evento = "CredencialActualizada", origen = "HttpAutenticado" }, ct);
    public Task CredencialRestablecidaAsync(int usuarioId, int actorId, CancellationToken ct) =>
        Registrar(actorId, null, "Usuario", usuarioId, "Modificacion", new { evento = "CredencialRestablecida", origen = "HttpAutenticado" }, ct);
    private Task Registrar(int actor, int? empresa, string entidad, int id, string accion, object cambios, CancellationToken ct) =>
        RegistrarClave(actor, empresa, entidad, new { Id = id }, accion, cambios, ct);
    private Task RegistrarClave(int actor, int? empresa, string entidad, object clave, string accion, object cambios, CancellationToken ct) =>
        repository.RegistrarAsync(new Auditoria
        {
            UsuarioId = actor, EmpresaId = empresa, FechaHoraCambio = reloj.GetUtcNow().UtcDateTime,
            Entidad = entidad, ClaveRegistro = JsonSerializer.Serialize(clave),
            Accion = accion, Cambios = JsonSerializer.Serialize(cambios)
        }, ct);
}

