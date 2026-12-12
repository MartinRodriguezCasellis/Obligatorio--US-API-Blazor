using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class EvaluacionRepository(SigaDbContext db) : IEvaluacionRepository
{
    public Task<EvaluacionTarea?> ObtenerAsync(int id, CancellationToken ct) =>
        db.EvaluacionesTarea.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, ct);

    public async Task<EvaluacionTarea?> BloquearAsync(int id, CancellationToken ct) => await Resolver(async () =>
        (await db.EvaluacionesTarea.FromSqlInterpolated($"SELECT * FROM `EvaluacionTarea` WHERE `Id` = {id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());

    public async Task<IReadOnlyList<EvaluacionTarea>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct) =>
        await db.EvaluacionesTarea.AsNoTracking().Where(e => e.Activo && e.Tarea.Campania.Potrero.Establecimiento.EmpresaId == empresaId &&
            (!tareaId.HasValue || e.TareaId == tareaId.Value))
            .OrderByDescending(e => e.FechaHoraEvaluacion).ThenByDescending(e => e.Id).ToListAsync(ct);

    public void Agregar(EvaluacionTarea evaluacion) => db.EvaluacionesTarea.Add(evaluacion);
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
