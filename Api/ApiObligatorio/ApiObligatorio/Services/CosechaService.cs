using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Campania;
using ApiObligatorio.DTOs.Cosecha;
using ApiObligatorio.DTOs.Validaciones;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class CosechaService(ICosechaRepository repository, ITareaRepository tareas, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria, TimeProvider reloj) : ICosechaService
{
    public async Task<CosechaDto?> ObtenerAsync(int tareaId, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        var c = await repository.ObtenerAsync(tareaId, ct);
        return c is null ? null : Mapear(c);
    }

    public async Task<(bool Creado, CosechaDto Dto)> PrepararAsync(int tareaId, PrepararCosechaDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, campania, empresa) = await ContextoTareaAsync(tareaId, false, ct);
        await SeleccionarCultivoAsync(campania, dto.CampaniaCultivoId, empresa, ct);
        var detalle = await repository.ObtenerAsync(tareaId, ct);
        var antes = detalle is null ? null : Mapear(detalle);
        if (detalle is null) { detalle = new Cosecha { TareaId = tareaId }; repository.Agregar(detalle); }
        detalle.CampaniaCultivoId = dto.CampaniaCultivoId; detalle.ProduccionKg = dto.ProduccionKg;
        detalle.SuperficieCosechadaHa = dto.SuperficieCosechadaHa; detalle.Destino = dto.Destino;
        await repository.GuardarAsync(ct);
        var respuesta = Mapear(detalle);
        await auditoria.CambioCosechaAsync(permisos.UsuarioId, empresa, antes, respuesta, ct);
        await tx.ConfirmarAsync(ct);
        return (antes is null, respuesta);
    }

    public async Task FinalizarAsync(int tareaId, FinalizarCosechaDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, campania, empresa) = await ContextoTareaAsync(tareaId, true, ct);
        var jornadas = tarea.Ejecuciones.Where(e => e.Activo).ToList();
        if (tarea.Estado != "EnCurso" || jornadas.Count == 0 || !tarea.CostoTotal.HasValue)
            throw Conflicto("Finalizar cosecha requiere tarea EnCurso, alguna jornada activa y costo conocido, incluido cero.");
        var detalle = await repository.ObtenerAsync(tareaId, ct) ?? throw Conflicto("Debe preparar el detalle de cosecha antes de finalizar.");
        var cultivo = await SeleccionarCultivoAsync(campania, detalle.CampaniaCultivoId, empresa, ct);
        ValidarDetalle(detalle);
        if ((await repository.ListarPorCultivoAsync(cultivo.Id, ct)).Any(c => c.Tarea.Activo && c.Tarea.Estado == "Realizada"))
            throw Conflicto("Ya existe una cosecha válida Realizada para el cultivo.");
        if (detalle.ProduccionKg == 0 && string.IsNullOrWhiteSpace(dto.Observaciones))
            throw Invalido("La producción cero exige una explicación explícita en esta confirmación.", nameof(dto.Observaciones));
        var fecha = FechasAgricolas.FechaLocal(jornadas.Max(e => e.FechaHoraRealizacion));
        ValidarFechaCultivo(campania, fecha);
        foreach (var e in jornadas) ValidarFechaCultivo(campania, FechasAgricolas.FechaLocal(e.FechaHoraRealizacion));
        var cierre = FechasAgricolas.NormalizarUtc(reloj.GetUtcNow());
        if (cierre < tarea.FechaHoraCreacion) throw Conflicto("La confirmación del servidor no puede preceder a la creación de la tarea.");
        var antesTarea = TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        var antesCultivo = Mapear(cultivo); var antesCampania = Mapear(campania);
        if (!string.IsNullOrWhiteSpace(dto.Observaciones))
            cultivo.Observaciones = AgregarObservaciones(cultivo.Observaciones, "Cosecha", dto.Observaciones);
        tarea.Estado = "Realizada"; tarea.CerradaPorId = permisos.UsuarioId; tarea.FechaHoraCierre = cierre;
        cultivo.Estado = "Cosechado"; cultivo.FechaFin = fecha;
        await repository.GuardarAsync(ct);
        var cerrarCampania = await CerrarCampaniaSiCorrespondeAsync(campania, ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Tarea", tarea.Id, antesTarea,
            TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen), ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "CampaniaCultivo", cultivo.Id, antesCultivo, Mapear(cultivo), ct);
        if (cerrarCampania) await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Campania", campania.Id, antesCampania, Mapear(campania), ct);
        await tx.ConfirmarAsync(ct);
    }

    public async Task DeclararPerdidaAsync(int campaniaId, int campaniaCultivoId, PerderCultivoDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campaniaId, OperacionEmpresa.Leer, ct);
        var (campania, empresa) = await ContextoCampaniaAsync(campaniaId, true, ct);
        var cultivo = campania.Cultivos.SingleOrDefault(c => c.Id == campaniaCultivoId) ?? throw new RecursoNoDisponibleException();
        ExigirCultivoEnCurso(cultivo);
        ValidarFechaCultivo(campania, dto.FechaFin!.Value);
        var cosechas = await repository.ListarPorCultivoAsync(cultivo.Id, ct);
        if (cosechas.Any(c => c.Tarea.Activo && c.Tarea.Estado == "Realizada"))
            throw Conflicto("El cultivo tiene una cosecha válida Realizada; no corresponde declarar una pérdida total.");
        if (cosechas.Any(c => c.Tarea.Activo && c.Tarea.Estado is "Pendiente" or "EnCurso"))
            throw Conflicto("Debe resolver las tareas de cosecha vinculadas al cultivo antes de declarar la pérdida.");
        var antesCultivo = Mapear(cultivo); var antesCampania = Mapear(campania);
        cultivo.Observaciones = AgregarObservaciones(cultivo.Observaciones, "Pérdida", dto.Observaciones);
        cultivo.Estado = "Perdido"; cultivo.FechaFin = dto.FechaFin.Value;
        await repository.GuardarAsync(ct);
        var cerrarCampania = await CerrarCampaniaSiCorrespondeAsync(campania, ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "CampaniaCultivo", cultivo.Id, antesCultivo, Mapear(cultivo), ct);
        if (cerrarCampania) await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Campania", campania.Id, antesCampania, Mapear(campania), ct);
        await tx.ConfirmarAsync(ct);
    }

    private async Task<(Tarea, Campania, int)> ContextoTareaAsync(int id, bool cierre, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, id, OperacionEmpresa.Leer, ct);
        var inicial = await tareas.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var (campania, empresa) = await ContextoCampaniaAsync(inicial.CampaniaId, cierre, ct);
        var actual = await tareas.ObtenerAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        await tareas.BloquearTipoAsync(actual.TipoTareaId, ct);
        var tarea = await tareas.BloquearAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (tarea.CampaniaId != campania.Id) throw Conflicto("El contexto cambió durante la operación.");
        if (!tarea.Activo || tarea.Estado is not ("Pendiente" or "EnCurso"))
            throw Conflicto("La cosecha requiere tarea activa Pendiente o EnCurso; no admite correcciones de cierres.");
        if (tarea.TipoTarea.Codigo != "COSECHA") throw Conflicto("La tarea debe tener el código estable COSECHA.");
        return (tarea, campania, empresa);
    }

    private async Task<(Campania, int)> ContextoCampaniaAsync(int id, bool cierre, CancellationToken ct)
    {
        Campania? inicial = null;
        if (cierre)
        {
            inicial = await campanias.ObtenerPorIdAsync(id, ct) ?? throw new RecursoNoDisponibleException();
            await campanias.BloquearPotreroAsync(inicial.PotreroId, ct);
        }
        var campania = await campanias.BloquearCampaniaAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, id, OperacionEmpresa.Campanias, ct);
        if (inicial is not null && inicial.PotreroId != campania.PotreroId) throw Conflicto("El contexto cambió durante la operación.");
        if (!campania.Activo || campania.FechaFin.HasValue) throw Conflicto("La operación requiere campaña activa y abierta.");
        return (campania, empresa);
    }

    private async Task<CampaniaCultivo> SeleccionarCultivoAsync(Campania campania, int id, int empresa, CancellationToken ct)
    {
        var referencia = await repository.ObtenerCultivoAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, referencia.CampaniaId, OperacionEmpresa.Leer, ct) != empresa)
            throw new RecursoNoDisponibleException();
        if (referencia.CampaniaId != campania.Id) throw Invalido("El cultivo debe pertenecer a la misma campaña de la tarea.", "CampaniaCultivoId");
        var cultivo = campania.Cultivos.Single(c => c.Id == id);
        ExigirCultivoEnCurso(cultivo);
        return cultivo;
    }

    private async Task<bool> CerrarCampaniaSiCorrespondeAsync(Campania campania, CancellationToken ct)
    {
        var cultivos = campania.Cultivos.Where(c => c.Activo).ToList();
        if (cultivos.Any(c => c.Estado == "EnCurso")) return false;
        if (cultivos.Count == 0 || cultivos.Any(c => c.Estado is not ("Cosechado" or "Perdido") || c.FechaFin is null))
            throw Conflicto("Todos los cultivos válidos deben estar Cosechados o Perdidos con fecha final.");
        var fin = cultivos.Max(c => c.FechaFin!.Value);
        if (cultivos.Any(c => c.FechaFin < campania.FechaInicio)) throw Conflicto("Las fechas agrícolas no son coherentes con el inicio de campaña.");
        var validas = (await repository.ListarTareasAsync(campania.Id, ct)).Where(t => t.Activo).ToList();
        if (validas.Any(t => t.Estado is not ("Realizada" or "Cancelada") || !t.CostoTotal.HasValue))
            throw Conflicto("Antes del último cierre debe resolver todas las tareas válidas y sus costos; no se cancelan automáticamente.");
        var hechos = (await repository.ListarEventosAsync(campania.Id, ct)).Where(e => e.Activo).Select(e => e.FechaHoraOcurrencia)
            .Concat(validas.Select(t => t.FechaHoraCreacion))
            .Concat(validas.SelectMany(t => t.Ejecuciones.Where(e => e.Activo)).Select(e => e.FechaHoraRealizacion));
        if (hechos.Select(FechasAgricolas.FechaLocal).Any(f => f < campania.FechaInicio || f > fin))
            throw Conflicto("El período final dejaría eventos, creación original de tareas o jornadas válidas fuera de la campaña.");
        var otras = await campanias.ListarValidasPorPotreroAsync(campania.PotreroId, ct);
        if (otras.Any(c => c.Id != campania.Id && (c.FechaFin is null || c.FechaFin > campania.FechaInicio) && fin > c.FechaInicio))
            throw Conflicto("El cierre se solapa con otro período válido del potrero.");
        campania.FechaFin = fin;
        await repository.GuardarAsync(ct);
        return true;
    }

    private static void ExigirCultivoEnCurso(CampaniaCultivo c)
    {
        if (!c.Activo || c.Estado != "EnCurso") throw Conflicto("El cultivo debe estar activo y EnCurso; no admite repetir ni corregir su cierre.");
    }
    private static void ValidarFechaCultivo(Campania campania, DateOnly fecha)
    {
        if (fecha < campania.FechaInicio || (campania.FechaFin.HasValue && fecha > campania.FechaFin.Value))
            throw Invalido("La fecha agrícola debe pertenecer al período de campaña.", "FechaFin");
    }
    private static void ValidarDetalle(Cosecha c)
    {
        if (c.ProduccionKg < 0 || c.ProduccionKg > 99999999999.999m || decimal.Round(c.ProduccionKg, 3) != c.ProduccionKg ||
            c.SuperficieCosechadaHa <= 0 || c.SuperficieCosechadaHa > 99999999.9999m || decimal.Round(c.SuperficieCosechadaHa, 4) != c.SuperficieCosechadaHa ||
            c.Destino is not ("Grano" or "Silo" or "Fardo" or "Otro")) throw Conflicto("El detalle de cosecha no es válido.");
    }
    private static string AgregarObservaciones(string? anterior, string origen, string texto)
    {
        var completo = (string.IsNullOrEmpty(anterior) ? "" : anterior + "\n\n") + origen + ": " + texto;
        if (!new TextUtf8Attribute().IsValid(completo)) throw Invalido("Las observaciones completas exceden los 65535 bytes de TEXT UTF-8.", "Observaciones");
        return completo;
    }
    private static ConflictoAccesoException Conflicto(string texto) => new(texto);
    private static ValidationException Invalido(string texto, string campo) => new(new ValidationResult(texto, [campo]), null, null);
    private static CosechaDto Mapear(Cosecha c) => new(c.TareaId, c.CampaniaCultivoId, c.ProduccionKg, c.SuperficieCosechadaHa, c.Destino);
    private static CampaniaCultivoDto Mapear(CampaniaCultivo c) => new(c.Id, c.CampaniaId, c.CultivoId, c.Estado, c.FechaFin, c.Observaciones, c.Activo);
    private static CampaniaDto Mapear(Campania c) => new(c.Id, c.PotreroId, c.FechaInicio, c.FechaFin, c.Activo, c.Cultivos.Select(Mapear).ToList());
}
