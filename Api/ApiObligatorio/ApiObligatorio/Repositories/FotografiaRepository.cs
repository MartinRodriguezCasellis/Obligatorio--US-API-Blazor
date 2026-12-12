using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class FotografiaRepository(SigaDbContext db) : IFotografiaRepository
{
    public Task<Fotografia?> ObtenerAsync(int id, CancellationToken ct) => db.Fotografias.AsNoTracking().SingleOrDefaultAsync(f => f.Id == id, ct);
    public async Task<Fotografia?> BloquearAsync(int id, CancellationToken ct) => await Resolver(async () =>
        (await db.Fotografias.FromSqlInterpolated($"SELECT * FROM `Fotografia` WHERE `Id` = {id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public async Task<IReadOnlyList<Fotografia>> ListarAsync(int empresaId, int? eventoId, int? ejecucionTareaId, bool incluirInactivas, CancellationToken ct) =>
        await db.Fotografias.AsNoTracking().Where(f => (incluirInactivas || f.Activo) &&
            (f.EventoId.HasValue ? f.Evento!.Campania.Potrero.Establecimiento.EmpresaId : f.EjecucionTarea!.Tarea.Campania.Potrero.Establecimiento.EmpresaId) == empresaId &&
            (!eventoId.HasValue || f.EventoId == eventoId) && (!ejecucionTareaId.HasValue || f.EjecucionTareaId == ejecucionTareaId))
            .OrderByDescending(f => f.FechaHoraToma).ThenByDescending(f => f.Id).ToListAsync(ct);
    public Task<Fotografia?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct) =>
        db.Fotografias.AsNoTracking().SingleOrDefaultAsync(f => f.TomadaPorId == autorId && f.ClaveCliente == clave, ct);
    public void Agregar(Fotografia fotografia) => db.Fotografias.Add(fotografia);
    public async Task GuardarAsync(CancellationToken ct) => await Resolver(() => db.SaveChangesAsync(ct));
    private static async Task<T> Resolver<T>(Func<Task<T>> accion)
    {
        try { return await accion(); }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(error); }
        catch (MySqlException error) when (error.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(error); }
    }
}
