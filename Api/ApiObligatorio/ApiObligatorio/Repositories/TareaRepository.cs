using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class TareaRepository(SigaDbContext db, IPermisosRepository permisos) : ITareaRepository
{
    private IQueryable<Tarea> Consultar() => db.Tareas.AsNoTracking().Include(t => t.TipoTarea).Include(t => t.EventoOrigen)
        .Include(t => t.Ejecuciones.Where(e => e.Activo))
        .Include(t => t.Evaluaciones.Where(e => e.Activo)).AsSplitQuery();
    public Task<Tarea?> ObtenerAsync(int id, CancellationToken ct) => Consultar().SingleOrDefaultAsync(t => t.Id == id, ct);
    public async Task<Tarea?> BloquearAsync(int id, CancellationToken ct) => await Resolver(async () =>
    {
        var tarea = (await db.Tareas.FromSqlInterpolated($"SELECT * FROM `Tarea` WHERE `Id` = {id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault();
        if (tarea is not null)
        {
            await db.Entry(tarea).Reference(t => t.TipoTarea).LoadAsync(ct);
            await db.Entry(tarea).Reference(t => t.EventoOrigen).LoadAsync(ct);
            await db.Entry(tarea).Collection(t => t.Ejecuciones).LoadAsync(ct);
            await db.Entry(tarea).Collection(t => t.Evaluaciones).LoadAsync(ct);
        }
        return tarea;
    });
    public async Task<IReadOnlyList<Tarea>> ListarAsync(int empresaId, int? campaniaId, int? eventoOrigenId, CancellationToken ct) =>
        await Consultar().Where(t => t.Activo && t.Campania.Potrero.Establecimiento.EmpresaId == empresaId &&
            (!campaniaId.HasValue || t.CampaniaId == campaniaId.Value) && (!eventoOrigenId.HasValue || t.EventoOrigenId == eventoOrigenId.Value))
            .OrderBy(t => t.Id).ToListAsync(ct);
    public Task<TipoTarea?> ObtenerTipoAsync(int id, CancellationToken ct) => db.TiposTarea.AsNoTracking().SingleOrDefaultAsync(t => t.Id == id, ct);
    public Task<Evento?> ObtenerEventoAsync(int id, CancellationToken ct) => db.Eventos.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, ct);
    public Task<Contratista?> ObtenerContratistaAsync(int id, CancellationToken ct) => db.Contratistas.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);
    public Task BloquearTipoAsync(int id, CancellationToken ct) => permisos.BloquearCatalogoAsync(CatalogoComun.TipoTarea, id, ct);
    public Task<bool> TieneDependenciasAsync(int id, CancellationToken ct) => db.Tareas.Where(t => t.Id == id).AnyAsync(t =>
        t.Ejecuciones.Any() || t.Evaluaciones.Any() || t.Cosecha != null || t.Insumos.Any() || t.Maquinarias.Any(), ct);
    public Task<bool> TieneEfectosPosterioresAsync(int id, CancellationToken ct) => db.Tareas.Where(t => t.Id == id)
        .AnyAsync(t => (t.Cosecha != null && t.Cosecha.ProduccionKg > 0) || t.Evaluaciones.Any(), ct);
    public void Agregar(Tarea tarea) => db.Tareas.Add(tarea);
    public async Task GuardarAsync(CancellationToken ct) => await Resolver(() => db.SaveChangesAsync(ct));
    private static async Task<T> Resolver<T>(Func<Task<T>> accion)
    {
        try { return await accion(); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(e); }
    }
}
