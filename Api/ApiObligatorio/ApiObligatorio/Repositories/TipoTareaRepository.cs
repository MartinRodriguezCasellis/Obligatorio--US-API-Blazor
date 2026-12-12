using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class TipoTareaRepository(SigaDbContext context) : ITipoTareaRepository
{
    public async Task<IReadOnlyList<TipoTarea>> ListarActivosAsync(CancellationToken cancellationToken) =>
        await context.TiposTarea.AsNoTracking().Where(entidad => entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<TipoTarea?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.TiposTarea.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> ExisteNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken) =>
        context.TiposTarea.AnyAsync(entidad => entidad.Nombre == nombre &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken) =>
        context.TiposTarea.AnyAsync(entidad => entidad.Codigo == codigo, cancellationToken);

    public async Task<bool> AgregarAsync(TipoTarea entidad, CancellationToken cancellationToken)
    {
        context.TiposTarea.Add(entidad);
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
