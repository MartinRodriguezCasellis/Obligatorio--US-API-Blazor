using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class CosechaRepository(SigaDbContext db) : ICosechaRepository
{
    public Task<Cosecha?> ObtenerAsync(int tareaId, CancellationToken ct) => db.Cosechas.SingleOrDefaultAsync(c => c.TareaId == tareaId, ct);
    public Task<CampaniaCultivo?> ObtenerCultivoAsync(int id, CancellationToken ct) => db.CampaniasCultivos.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);
    public async Task<IReadOnlyList<Cosecha>> ListarPorCultivoAsync(int id, CancellationToken ct) =>
        await db.Cosechas.AsNoTracking().Include(c => c.Tarea).Where(c => c.CampaniaCultivoId == id).ToListAsync(ct);
    public async Task<IReadOnlyList<Tarea>> ListarTareasAsync(int campaniaId, CancellationToken ct) =>
        await db.Tareas.AsNoTracking().Include(t => t.Ejecuciones).Where(t => t.CampaniaId == campaniaId).ToListAsync(ct);
    public async Task<IReadOnlyList<Evento>> ListarEventosAsync(int campaniaId, CancellationToken ct) =>
        await db.Eventos.AsNoTracking().Where(e => e.CampaniaId == campaniaId).ToListAsync(ct);
    public void Agregar(Cosecha cosecha) => db.Cosechas.Add(cosecha);
    public async Task GuardarAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(e); }
    }
}
