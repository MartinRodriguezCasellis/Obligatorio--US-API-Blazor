using System.Data;
using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class CampaniaRepository(SigaDbContext context) : ICampaniaRepository
{
    public Task<ITransaccionCampania> IniciarTransaccionAsync(CancellationToken cancellationToken) =>
        ResolverConflictosAsync<ITransaccionCampania>(async () => new TransaccionCampania(
            await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken)));

    public async Task BloquearPotreroAsync(int id, CancellationToken cancellationToken)
    {
        await ResolverConflictosAsync(() => context.Potreros
            .FromSqlInterpolated($"SELECT * FROM `Potrero` WHERE `Id` = {id} FOR UPDATE")
            .ToListAsync(cancellationToken));
    }

    public Task<Potrero?> ObtenerContextoPotreroAsync(int id, CancellationToken cancellationToken) =>
        context.Potreros.AsNoTracking().Include(p => p.Establecimiento).ThenInclude(e => e.Empresa)
            .SingleOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Campania?> BloquearCampaniaAsync(int id, CancellationToken cancellationToken) =>
        ResolverConflictosAsync(async () =>
        {
            var filas = await context.Campanias
                .FromSqlInterpolated($"SELECT * FROM `Campania` WHERE `Id` = {id} FOR UPDATE")
                .ToListAsync(cancellationToken);
            var campania = filas.SingleOrDefault();
            if (campania is not null)
                await context.Entry(campania).Collection(c => c.Cultivos).LoadAsync(cancellationToken);
            return campania;
        });

    public async Task<IReadOnlyList<Campania>> ListarValidasPorPotreroAsync(int potreroId, CancellationToken cancellationToken) =>
        await context.Campanias.AsNoTracking()
            .Where(c => c.PotreroId == potreroId && c.Activo).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Cultivo>> ObtenerCultivosAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        await context.Cultivos.AsNoTracking().Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Campania>> ListarPorEmpresaAsync(int empresaId, int? potreroId, CancellationToken cancellationToken) =>
        await context.Campanias.AsNoTracking().Include(c => c.Cultivos)
            .Where(c => c.Activo && c.Potrero.Establecimiento.EmpresaId == empresaId &&
                (!potreroId.HasValue || c.PotreroId == potreroId.Value))
            .OrderBy(c => c.Id).ToListAsync(cancellationToken);

    public Task<Campania?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Campanias.AsNoTracking().Include(c => c.Cultivos)
            .SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public void Agregar(Campania campania) => context.Campanias.Add(campania);
    public void AgregarCultivo(CampaniaCultivo cultivo) => context.CampaniasCultivos.Add(cultivo);

    public async Task GuardarCambiosAsync(CancellationToken cancellationToken) =>
        await ResolverConflictosAsync(() => context.SaveChangesAsync(cancellationToken));

    private static async Task<T> ResolverConflictosAsync<T>(Func<Task<T>> operacion)
    {
        try
        {
            return await operacion();
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        {
            throw new ConflictoPersistenciaCampaniaException(error);
        }
        catch (MySqlException error) when (error.Number is 1062 or 1205 or 1213)
        {
            throw new ConflictoPersistenciaCampaniaException(error);
        }
    }

    private sealed class TransaccionCampania(IDbContextTransaction transaction) : ITransaccionCampania
    {
        public async Task ConfirmarAsync(CancellationToken cancellationToken) =>
            await ResolverConflictosAsync(async () =>
            {
                await transaction.CommitAsync(cancellationToken);
                return true;
            });

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}

