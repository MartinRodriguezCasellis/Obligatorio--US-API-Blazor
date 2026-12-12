using ApiObligatorio.Data;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
namespace ApiObligatorio.Repositories;

public sealed class ProblemasTratamientosRepository(SigaDbContext db) : IProblemasTratamientosRepository
{
    public async Task<ContextoProblemasDto?> ContextoAsync(int empresaId, ConsultaProblemasTratamientosDto q, CancellationToken ct)
    {
        var empresa = await db.Empresas.AsNoTracking().Where(e => e.Id == empresaId)
            .Select(e => new ReferenciaHistoriaDto(e.Id, e.Nombre, e.Activo)).SingleOrDefaultAsync(ct);
        if (empresa is null) return null;
        ReferenciaHistoriaDto? establecimiento = null, potrero = null;
        if (q.EstablecimientoId is { } establecimientoId)
        {
            establecimiento = await db.Establecimientos.AsNoTracking().Where(e => e.Id == establecimientoId && e.EmpresaId == empresaId)
                .Select(e => new ReferenciaHistoriaDto(e.Id, e.Nombre, e.Activo)).SingleOrDefaultAsync(ct);
            if (establecimiento is null) return null;
        }
        if (q.PotreroId is { } potreroId)
        {
            var p = await db.Potreros.AsNoTracking().Where(p => p.Id == potreroId && p.Establecimiento.EmpresaId == empresaId &&
                    (!q.EstablecimientoId.HasValue || p.EstablecimientoId == q.EstablecimientoId))
                .Select(p => new { Potrero = new ReferenciaHistoriaDto(p.Id, p.Nombre, p.Activo),
                    Establecimiento = new ReferenciaHistoriaDto(p.EstablecimientoId, p.Establecimiento.Nombre, p.Establecimiento.Activo) })
                .SingleOrDefaultAsync(ct);
            if (p is null) return null;
            potrero = p.Potrero; establecimiento ??= p.Establecimiento;
        }
        return new(empresa, establecimiento, potrero, q.Desde!.Value, q.Hasta!.Value, q.Corte!.Value);
    }

    private IQueryable<Evento> Eventos(ContextoProblemasDto c, DateTime inicio, DateTime fin) =>
        db.Eventos.AsNoTracking().Where(e => e.Activo && e.Campania.Potrero.Establecimiento.EmpresaId == c.Empresa.Id &&
            (c.Establecimiento == null || e.Campania.Potrero.EstablecimientoId == c.Establecimiento.Id) &&
            (c.Potrero == null || e.Campania.PotreroId == c.Potrero.Id) && e.FechaHoraOcurrencia >= inicio && e.FechaHoraOcurrencia < fin);

    private IQueryable<Tarea> Tareas(ContextoProblemasDto c, DateTime inicio, DateTime fin, DateTime corte)
    {
        var eventos = Eventos(c, inicio, fin);
        return db.Tareas.AsNoTracking().Where(t => t.Activo && t.Estado == "Realizada" &&
            eventos.Any(e => e.Id == t.EventoOrigenId && e.CampaniaId == t.CampaniaId) &&
            t.Ejecuciones.Any(j => j.Activo) && t.Ejecuciones.Where(j => j.Activo).Max(j => j.FechaHoraRealizacion) < corte);
    }

    public Task<bool> ContieneTratamientoAsync(ContextoProblemasDto c, DateTime inicio, DateTime fin, DateTime corte,
        int tareaId, CancellationToken ct) => Tareas(c, inicio, fin, corte).AnyAsync(t => t.Id == tareaId, ct);

    public async Task<ProblemasTratamientosDto> ConsultarAsync(ContextoProblemasDto contexto,
        ConsultaProblemasTratamientosDto q, DateTime inicio, DateTime fin, DateTime corte, CancellationToken ct)
    {
        var eventos = Eventos(contexto, inicio, fin);
        var tareas = Tareas(contexto, inicio, fin, corte);
        var actuales = tareas.Select(t => t.Evaluaciones.Where(e => e.Activo && e.FechaHoraEvaluacion < corte)
            .OrderByDescending(e => e.FechaHoraEvaluacion).ThenByDescending(e => e.Id).Select(e => e.Resultado).FirstOrDefault());
        var resultados = await actuales.GroupBy(x => 1).Select(g => new ResultadosTratamientosDto(g.Count(),
            g.Count(x => x == "Resuelto"), g.Count(x => x == "Parcial"), g.Count(x => x == "NoResuelto"),
            g.Count(x => x == "NoConcluyente"), g.Count(x => x == null))).SingleOrDefaultAsync(ct)
            ?? new(0, 0, 0, 0, 0, 0);
        var resumen = new ResumenProblemasDto(await eventos.CountAsync(ct), resultados);
        ProblemasTratamientosDto Respuesta(int total) => new(contexto, resumen, q.Seccion, q.Pagina, q.TamanoPagina, total);
        var salto = (q.Pagina - 1) * q.TamanoPagina;
        if (q.Seccion == "Frecuencias")
        {
            var frecuencias = eventos.GroupBy(e => new
            {
                EstablecimientoId = e.Campania.Potrero.EstablecimientoId, Establecimiento = e.Campania.Potrero.Establecimiento.Nombre,
                EstablecimientoActivo = e.Campania.Potrero.Establecimiento.Activo,
                e.Campania.PotreroId, Potrero = e.Campania.Potrero.Nombre, PotreroActivo = e.Campania.Potrero.Activo,
                e.TipoEventoId, Problema = e.TipoEvento.Nombre, e.TipoEvento.Categoria, TipoActivo = e.TipoEvento.Activo
            });
            return Respuesta(await frecuencias.CountAsync(ct)) with
            {
                Frecuencias = await frecuencias.OrderBy(g => g.Key.TipoEventoId).ThenByDescending(g => g.Count()).ThenBy(g => g.Key.PotreroId)
                    .Skip(salto).Take(q.TamanoPagina).Select(g => new FrecuenciaProblemaDto(
                        new(g.Key.EstablecimientoId, g.Key.Establecimiento, g.Key.EstablecimientoActivo),
                        new(g.Key.PotreroId, g.Key.Potrero, g.Key.PotreroActivo), new(g.Key.TipoEventoId, g.Key.Problema, g.Key.TipoActivo),
                        g.Key.Categoria, g.Count())).ToListAsync(ct)
            };
        }

        var claves = tareas.Select(t => new
        {
            t.Id,
            GrupoId = tareas.Where(o => o.TipoTareaId == t.TipoTareaId && o.EventoOrigen!.TipoEventoId == t.EventoOrigen!.TipoEventoId &&
                !t.Insumos.Any(i => i.Activo && !o.Insumos.Any(j => j.Activo && j.InsumoId == i.InsumoId)) &&
                !o.Insumos.Any(j => j.Activo && !t.Insumos.Any(i => i.Activo && i.InsumoId == j.InsumoId))).Min(o => o.Id),
            Resultado = t.Evaluaciones.Where(e => e.Activo && e.FechaHoraEvaluacion < corte)
                .OrderByDescending(e => e.FechaHoraEvaluacion).ThenByDescending(e => e.Id).Select(e => e.Resultado).FirstOrDefault()
        });
        if (q.Seccion == "Tratamientos")
        {
            var grupos = claves.GroupBy(t => t.GrupoId);
            var pagina = await grupos.OrderBy(g => g.Key).Skip(salto).Take(q.TamanoPagina)
                .Select(g => new { Id = g.Key, Resultados = new ResultadosTratamientosDto(g.Count(),
                    g.Count(t => t.Resultado == "Resuelto"), g.Count(t => t.Resultado == "Parcial"),
                    g.Count(t => t.Resultado == "NoResuelto"), g.Count(t => t.Resultado == "NoConcluyente"),
                    g.Count(t => t.Resultado == null)) }).ToListAsync(ct);
            var ids = pagina.Select(g => g.Id).ToArray();
            var nombres = await tareas.Where(t => ids.Contains(t.Id)).Select(t => new
            {
                t.Id, Problema = new ReferenciaHistoriaDto(t.EventoOrigen!.TipoEventoId, t.EventoOrigen.TipoEvento.Nombre, t.EventoOrigen.TipoEvento.Activo),
                t.EventoOrigen.TipoEvento.Categoria, Tipo = new ReferenciaHistoriaDto(t.TipoTareaId, t.TipoTarea.Nombre, t.TipoTarea.Activo)
            }).ToDictionaryAsync(t => t.Id, ct);
            var insumos = await InsumosAsync(ids, ct);
            return Respuesta(await grupos.CountAsync(ct)) with
            {
                Tratamientos = pagina.Select(g => new GrupoTratamientosDto(g.Id, nombres[g.Id].Problema, nombres[g.Id].Categoria,
                    nombres[g.Id].Tipo, insumos.Where(i => i.TareaId == g.Id).Select(i => i.Dato.Insumo).ToList(), g.Resultados)).ToList()
            };
        }

        var seleccion = tareas;
        if (q.TareaReferenciaId is { } referencia)
        {
            var grupo = await claves.Where(t => t.Id == referencia).Select(t => t.GrupoId).SingleAsync(ct);
            seleccion = tareas.Where(t => claves.Any(k => k.Id == t.Id && k.GrupoId == grupo));
        }
        var filas = await seleccion.OrderBy(t => t.Id).Skip(salto).Take(q.TamanoPagina).Select(t => new
        {
            t.Id, t.Descripcion, EventoId = t.EventoOrigenId!.Value, Ocurrencia = t.EventoOrigen!.FechaHoraOcurrencia,
            Contexto = new ContextoHistoriaDto(new(t.Campania.Potrero.Establecimiento.EmpresaId, t.Campania.Potrero.Establecimiento.Empresa.Nombre, t.Campania.Potrero.Establecimiento.Empresa.Activo),
                new(t.Campania.Potrero.EstablecimientoId, t.Campania.Potrero.Establecimiento.Nombre, t.Campania.Potrero.Establecimiento.Activo),
                new(t.Campania.PotreroId, t.Campania.Potrero.Nombre, t.Campania.Potrero.Activo), t.CampaniaId, t.Campania.FechaInicio, t.Campania.FechaFin, t.Campania.Activo),
            Problema = new ReferenciaHistoriaDto(t.EventoOrigen.TipoEventoId, t.EventoOrigen.TipoEvento.Nombre, t.EventoOrigen.TipoEvento.Activo),
            Tipo = new ReferenciaHistoriaDto(t.TipoTareaId, t.TipoTarea.Nombre, t.TipoTarea.Activo),
            Ejecucion = t.Ejecuciones.Where(j => j.Activo).Max(j => j.FechaHoraRealizacion),
            EvaluacionId = t.Evaluaciones.Where(e => e.Activo && e.FechaHoraEvaluacion < corte)
                .OrderByDescending(e => e.FechaHoraEvaluacion).ThenByDescending(e => e.Id).Select(e => (int?)e.Id).FirstOrDefault(),
            SolucionId = t.Evaluaciones.Where(e => e.Activo && e.FechaHoraEvaluacion < corte && e.Resultado == "Resuelto")
                .OrderBy(e => e.FechaHoraEvaluacion).ThenBy(e => e.Id).Select(e => (int?)e.Id).FirstOrDefault()
        }).ToListAsync(ct);
        var tareasIds = filas.Select(t => t.Id).ToArray();
        var evaluacionesIds = filas.SelectMany(t => new[] { t.EvaluacionId, t.SolucionId }).Where(i => i.HasValue).Select(i => i!.Value).Distinct().ToArray();
        var evaluaciones = await db.EvaluacionesTarea.AsNoTracking().Where(e => evaluacionesIds.Contains(e.Id)).Select(e =>
            new ComprobacionTratamientoDto(e.Id, new DateTimeOffset(e.FechaHoraEvaluacion, TimeSpan.Zero), e.Resultado,
                new(e.EvaluadaPorId, e.EvaluadaPor.NombreCompleto, e.EvaluadaPor.Activo))).ToDictionaryAsync(e => e.Id, ct);
        var cantidades = await InsumosAsync(tareasIds, ct);
        return Respuesta(await seleccion.CountAsync(ct)) with
        {
            Tareas = filas.Select(t => new TareaTratamientoDto(t.Id, t.Descripcion, t.Contexto, t.EventoId,
                new(t.Ocurrencia, TimeSpan.Zero), t.Problema, t.Tipo, new(t.Ejecucion, TimeSpan.Zero),
                cantidades.Where(i => i.TareaId == t.Id).Select(i => i.Dato).ToList(),
                t.EvaluacionId.HasValue ? evaluaciones[t.EvaluacionId.Value] : null,
                t.SolucionId.HasValue ? evaluaciones[t.SolucionId.Value] : null)).ToList()
        };
    }

    private sealed record InsumoDeTarea(int TareaId, InsumoTratamientoDto Dato);
    private Task<List<InsumoDeTarea>> InsumosAsync(int[] tareas, CancellationToken ct) =>
        db.TareasInsumos.AsNoTracking().Where(i => tareas.Contains(i.TareaId) && i.Activo).OrderBy(i => i.TareaId).ThenBy(i => i.InsumoId)
            .Select(i => new InsumoDeTarea(i.TareaId, new(new(i.InsumoId, i.Insumo.Nombre, i.Insumo.Activo), i.Cantidad, i.Insumo.UnidadMedida))).ToListAsync(ct);
}
