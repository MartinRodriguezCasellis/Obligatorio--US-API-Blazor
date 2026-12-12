using ApiObligatorio.Data;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace ApiObligatorio.Repositories;

public sealed class HistoriaCampaniaRepository(SigaDbContext db) : IHistoriaCampaniaRepository
{
    public Task<ContextoHistoriaDto?> ContextoAsync(int id, CancellationToken ct) =>
        db.Campanias.AsNoTracking().Where(c => c.Id == id).Select(c => new ContextoHistoriaDto(
            new(c.Potrero.Establecimiento.EmpresaId, c.Potrero.Establecimiento.Empresa.Nombre, c.Potrero.Establecimiento.Empresa.Activo),
            new(c.Potrero.EstablecimientoId, c.Potrero.Establecimiento.Nombre, c.Potrero.Establecimiento.Activo),
            new(c.PotreroId, c.Potrero.Nombre, c.Potrero.Activo), c.Id, c.FechaInicio, c.FechaFin, c.Activo))
            .SingleOrDefaultAsync(ct);

    public Task<bool> ContieneEventoAsync(int campania, int evento, CancellationToken ct) =>
        db.Eventos.AnyAsync(e => e.Id == evento && e.CampaniaId == campania, ct);
    public Task<bool> ContieneTareaAsync(int campania, int tarea, int? evento, CancellationToken ct) =>
        db.Tareas.AnyAsync(t => t.Id == tarea && t.CampaniaId == campania &&
            (!evento.HasValue || t.EventoOrigenId == evento), ct);

    public async Task<HistoriaCampaniaDto> ConsultarAsync(ContextoHistoriaDto contexto, ConsultaHistoriaDto q, CancellationToken ct)
    {
        var id = contexto.CampaniaId;
        var eventos = db.Eventos.AsNoTracking().Where(e => e.CampaniaId == id &&
            (q.IncluirInvalidados || e.Activo) && (!q.EventoId.HasValue || e.Id == q.EventoId) &&
            (!q.TareaId.HasValue || e.Tareas.Any(t => t.Id == q.TareaId)));
        var tareas = db.Tareas.AsNoTracking().Where(t => t.CampaniaId == id &&
            (!q.EventoId.HasValue || t.EventoOrigenId == q.EventoId) && (!q.TareaId.HasValue || t.Id == q.TareaId));
        HistoriaCampaniaDto Respuesta(int total) => new(contexto, q.Seccion, q.Pagina, q.TamanoPagina, total);
        var salto = (q.Pagina - 1) * q.TamanoPagina;
        switch (q.Seccion)
        {
            case "Eventos":
                return Respuesta(await eventos.CountAsync(ct)) with
                {
                    Eventos = await eventos.OrderBy(e => e.FechaHoraOcurrencia).ThenBy(e => e.Id)
                        .Skip(salto).Take(q.TamanoPagina).Select(e => new EventoHistoriaDto(e.Id,
                            new(e.TipoEventoId, e.TipoEvento.Nombre, e.TipoEvento.Activo), e.TipoEvento.Categoria,
                            new(e.RegistradoPorId, e.RegistradoPor.NombreCompleto, e.RegistradoPor.Activo),
                            new DateTimeOffset(e.FechaHoraOcurrencia, TimeSpan.Zero), e.Descripcion, e.Activo)).ToListAsync(ct)
                };
            case "Tareas":
                var ts = tareas.Where(t => q.IncluirInvalidados || t.Activo);
                return Respuesta(await ts.CountAsync(ct)) with
                {
                    Tareas = await ts.OrderBy(t => t.FechaHoraCreacion).ThenBy(t => t.Id)
                        .Skip(salto).Take(q.TamanoPagina).Select(t => new TareaHistoriaDto(t.Id, t.EventoOrigenId,
                            t.EventoOrigen == null ? null : t.EventoOrigen.Activo,
                            new(t.TipoTareaId, t.TipoTarea.Nombre, t.TipoTarea.Activo),
                            new(t.CreadaPorId, t.CreadaPor.NombreCompleto, t.CreadaPor.Activo),
                            t.Contratista == null ? null : new(t.Contratista.Id, t.Contratista.NombreORazonSocial, t.Contratista.Activo),
                            new DateTimeOffset(t.FechaHoraCreacion, TimeSpan.Zero), t.Descripcion, t.Estado, t.Activo)).ToListAsync(ct)
                };
            case "Jornadas":
                var js = db.EjecucionesTarea.AsNoTracking().Where(j => tareas.Any(t => t.Id == j.TareaId) &&
                    (q.IncluirInvalidados || (j.Activo && j.Tarea.Activo)));
                return Respuesta(await js.CountAsync(ct)) with
                {
                    Jornadas = await js.OrderBy(j => j.FechaHoraRealizacion).ThenBy(j => j.Id)
                        .Skip(salto).Take(q.TamanoPagina).Select(j => new JornadaHistoriaDto(j.Id, j.TareaId, j.Tarea.Activo,
                            new(j.RegistradaPorId, j.RegistradaPor.NombreCompleto, j.RegistradaPor.Activo),
                            j.RealizadaPor == null ? null : new(j.RealizadaPor.Id, j.RealizadaPor.NombreCompleto, j.RealizadaPor.Activo),
                            new DateTimeOffset(j.FechaHoraRealizacion, TimeSpan.Zero), j.SuperficieTrabajadaHa, j.Observaciones, j.Activo)).ToListAsync(ct)
                };
            case "Insumos":
                var ins = db.TareasInsumos.AsNoTracking().Where(i => tareas.Any(t => t.Id == i.TareaId) &&
                    (q.IncluirInvalidados || (i.Activo && i.Tarea.Activo)));
                return Respuesta(await ins.CountAsync(ct)) with
                {
                    Insumos = await ins.OrderBy(i => i.TareaId).ThenBy(i => i.InsumoId).Skip(salto).Take(q.TamanoPagina)
                        .Select(i => new InsumoHistoriaDto(i.TareaId, i.Tarea.Activo,
                            new(i.InsumoId, i.Insumo.Nombre, i.Insumo.Activo), i.Cantidad, i.Insumo.UnidadMedida, i.Activo)).ToListAsync(ct)
                };
            case "Maquinarias":
                var ms = db.TareasMaquinarias.AsNoTracking().Where(m => tareas.Any(t => t.Id == m.TareaId) &&
                    (q.IncluirInvalidados || (m.Activo && m.Tarea.Activo)));
                return Respuesta(await ms.CountAsync(ct)) with
                {
                    Maquinarias = await ms.OrderBy(m => m.TareaId).ThenBy(m => m.MaquinariaId).Skip(salto).Take(q.TamanoPagina)
                        .Select(m => new MaquinariaHistoriaDto(m.TareaId, m.Tarea.Activo,
                            new(m.MaquinariaId, m.Maquinaria.Nombre, m.Maquinaria.Activo), m.Activo)).ToListAsync(ct)
                };
            default: throw new ArgumentException("Sección no válida.", nameof(q));
        }
    }
}
