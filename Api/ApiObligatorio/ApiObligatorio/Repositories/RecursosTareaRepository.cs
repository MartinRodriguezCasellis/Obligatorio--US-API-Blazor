using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class RecursosTareaRepository(SigaDbContext db) : IRecursosTareaRepository
{
    public bool TieneTransaccion => db.Database.CurrentTransaction is not null;
    public Task<Insumo?> ObtenerInsumoAsync(int id, CancellationToken ct) => db.Insumos.SingleOrDefaultAsync(i => i.Id == id, ct);
    public Task<Maquinaria?> ObtenerMaquinariaAsync(int id, CancellationToken ct) => db.Maquinarias.SingleOrDefaultAsync(m => m.Id == id, ct);
    public Task<TareaInsumo?> ObtenerUsoInsumoAsync(int tareaId, int insumoId, CancellationToken ct) => db.TareasInsumos.Include(i => i.Insumo).SingleOrDefaultAsync(i => i.TareaId == tareaId && i.InsumoId == insumoId, ct);
    public Task<TareaMaquinaria?> ObtenerUsoMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct) => db.TareasMaquinarias.Include(m => m.Maquinaria).SingleOrDefaultAsync(m => m.TareaId == tareaId && m.MaquinariaId == maquinariaId, ct);
    public async Task<IReadOnlyList<TareaInsumo>> ListarInsumosAsync(int tareaId, int empresaId, CancellationToken ct) => await db.TareasInsumos.AsNoTracking().Include(i => i.Insumo)
        .Where(i => i.TareaId == tareaId && i.Activo && i.Insumo.EmpresaId == empresaId).OrderBy(i => i.InsumoId).ToListAsync(ct);
    public async Task<IReadOnlyList<TareaMaquinaria>> ListarMaquinariasAsync(int tareaId, int empresaId, CancellationToken ct) => await db.TareasMaquinarias.AsNoTracking().Include(m => m.Maquinaria)
        .Where(m => m.TareaId == tareaId && m.Activo && m.Maquinaria.EmpresaId == empresaId).OrderBy(m => m.MaquinariaId).ToListAsync(ct);
    public void Agregar(TareaInsumo uso) => db.TareasInsumos.Add(uso);
    public void Agregar(TareaMaquinaria uso) => db.TareasMaquinarias.Add(uso);
    public async Task GuardarAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 }) { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213) { throw new ConflictoPersistenciaAccesoException(e); }
    }
}
