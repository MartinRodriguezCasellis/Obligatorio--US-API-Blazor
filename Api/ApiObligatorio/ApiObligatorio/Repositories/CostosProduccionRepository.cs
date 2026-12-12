using ApiObligatorio.Data;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace ApiObligatorio.Repositories;

public sealed class CostosProduccionRepository(SigaDbContext db) : ICostosProduccionRepository
{
    public async Task<CostosProduccionDto> ConsultarAsync(ContextoHistoriaDto contexto, ConsultaCostosProduccionDto q, CancellationToken ct)
    {
        var id = contexto.CampaniaId;
        var tareas = db.Tareas.AsNoTracking().Where(t => t.CampaniaId == id && t.Activo);
        var cosechas = db.Cosechas.AsNoTracking().Where(c => c.Tarea.CampaniaId == id && c.Tarea.Activo &&
            c.Tarea.Estado == "Realizada" && c.CampaniaCultivo.CampaniaId == id);
        var cultivos = db.CampaniasCultivos.AsNoTracking().Where(c => c.CampaniaId == id && c.Activo);

        var costos = await tareas.GroupBy(t => t.CampaniaId).Select(g => new
        {
            Cantidad = g.Count(), Conocidos = g.Count(t => t.CostoTotal.HasValue), Subtotal = g.Sum(t => t.CostoTotal)
        }).SingleOrDefaultAsync(ct);
        var produccion = await cosechas.GroupBy(c => c.Tarea.CampaniaId).Select(g => new
        {
            Cantidad = g.Count(), Kg = g.Sum(c => c.ProduccionKg)
        }).SingleOrDefaultAsync(ct);
        var estados = await cultivos.GroupBy(c => c.CampaniaId).Select(g => new
        {
            Cantidad = g.Count(), EnCurso = g.Count(c => c.Estado == "EnCurso"),
            Cosechados = g.Count(c => c.Estado == "Cosechado"), Perdidos = g.Count(c => c.Estado == "Perdido")
        }).SingleOrDefaultAsync(ct);
        var resumen = new ResumenCostosProduccionDto(costos?.Cantidad ?? 0, costos?.Conocidos ?? 0,
            (costos?.Cantidad ?? 0) - (costos?.Conocidos ?? 0), costos?.Subtotal ?? 0m,
            produccion?.Cantidad ?? 0, produccion?.Kg ?? 0m, estados?.EnCurso ?? 0,
            estados?.Cosechados ?? 0, estados?.Perdidos ?? 0);
        CostosProduccionDto Respuesta(int total) => new(contexto, resumen, q.Seccion, q.Pagina, q.TamanoPagina, total);
        var salto = (q.Pagina - 1) * q.TamanoPagina;
        switch (q.Seccion)
        {
            case "Tareas":
                return Respuesta(resumen.TareasValidas) with
                {
                    Tareas = await tareas.OrderBy(t => t.Id).Skip(salto).Take(q.TamanoPagina)
                        .Select(t => new TareaCostoDto(t.Id, t.Descripcion,
                            new(t.TipoTareaId, t.TipoTarea.Nombre, t.TipoTarea.Activo),
                            t.Contratista == null ? null : new(t.Contratista.Id, t.Contratista.NombreORazonSocial, t.Contratista.Activo),
                            t.Estado, t.CostoTotal)).ToListAsync(ct)
                };
            case "Cosechas":
                return Respuesta(resumen.CosechasConsolidadas) with
                {
                    Cosechas = await cosechas.OrderBy(c => c.TareaId).Skip(salto).Take(q.TamanoPagina)
                        .Select(c => new CosechaProduccionDto(c.TareaId, c.Tarea.Descripcion, c.CampaniaCultivoId,
                            c.CampaniaCultivo.Activo, new(c.CampaniaCultivo.CultivoId, c.CampaniaCultivo.Cultivo.Nombre,
                                c.CampaniaCultivo.Cultivo.Activo), c.Destino, c.ProduccionKg, c.SuperficieCosechadaHa)).ToListAsync(ct)
                };
            case "Cultivos":
                return Respuesta(estados?.Cantidad ?? 0) with
                {
                    Cultivos = await cultivos.OrderBy(c => c.Id).Skip(salto).Take(q.TamanoPagina)
                        .Select(c => new CultivoProduccionDto(c.Id, new(c.CultivoId, c.Cultivo.Nombre, c.Cultivo.Activo),
                            c.Estado, c.FechaFin, c.Observaciones)).ToListAsync(ct)
                };
            default: throw new ArgumentException("Sección no válida.", nameof(q));
        }
    }
}
