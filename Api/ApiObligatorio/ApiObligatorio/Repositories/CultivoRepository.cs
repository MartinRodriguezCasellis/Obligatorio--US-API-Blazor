using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class CultivoRepository(SigaDbContext context) : ICultivoRepository
{
    public async Task<IReadOnlyList<Cultivo>> ListarActivosAsync(CancellationToken cancellationToken) =>
        await context.Cultivos.AsNoTracking().Where(entidad => entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<Cultivo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Cultivos.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> ExisteNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken) =>
        context.Cultivos.AnyAsync(entidad => entidad.Nombre == nombre &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public async Task<bool> AgregarAsync(Cultivo entidad, CancellationToken cancellationToken)
    {
        context.Cultivos.Add(entidad);
        return await GuardarCambiosAsync(cancellationToken);
    }

    public async Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return false;
        }
    }
}
