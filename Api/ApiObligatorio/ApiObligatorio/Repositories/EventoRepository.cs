using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class EventoRepository(SigaDbContext db, IPermisosRepository permisos) : IEventoRepository
{
    public Task<Evento?> ObtenerAsync(int id, CancellationToken ct) => db.Eventos.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, ct);
    public async Task<Evento?> BloquearAsync(int id, CancellationToken ct) => await Resolver(async () =>
        (await db.Eventos.FromSqlInterpolated($"SELECT * FROM `Evento` WHERE `Id` = {id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public async Task<IReadOnlyList<Evento>> ListarAsync(int empresaId, int? campaniaId, CancellationToken ct) =>
        await db.Eventos.AsNoTracking().Where(e => e.Activo && e.Campania.Potrero.Establecimiento.EmpresaId == empresaId &&
            (!campaniaId.HasValue || e.CampaniaId == campaniaId.Value)).OrderBy(e => e.Id).ToListAsync(ct);
    public Task BloquearTipoAsync(int id, CancellationToken ct) => permisos.BloquearCatalogoAsync(CatalogoComun.TipoEvento, id, ct);
    public Task<TipoEvento?> ObtenerTipoAsync(int id, CancellationToken ct) => db.TiposEvento.AsNoTracking().SingleOrDefaultAsync(t => t.Id == id, ct);
    public Task<bool> TieneTareasValidasAsync(int id, CancellationToken ct) => db.Tareas.AnyAsync(t => t.EventoOrigenId == id && t.Activo, ct);
    public Task<Evento?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct) =>
        db.Eventos.AsNoTracking().SingleOrDefaultAsync(e => e.RegistradoPorId == autorId && e.ClaveCliente == clave, ct);
    public void Agregar(Evento evento) => db.Eventos.Add(evento);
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
