using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class TipoEventoRepository(SigaDbContext context) : ITipoEventoRepository
{
    public async Task<IReadOnlyList<TipoEvento>> ListarActivosAsync(CancellationToken cancellationToken) =>
        await context.TiposEvento.AsNoTracking().Where(entidad => entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<TipoEvento?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.TiposEvento.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> TieneEventosAsync(int id, CancellationToken cancellationToken) =>
        context.Eventos.AnyAsync(evento => evento.TipoEventoId == id, cancellationToken);

    public Task<bool> ExisteNombreEnCategoriaAsync(string categoria, string nombre, int? exceptoId, CancellationToken cancellationToken) =>
        context.TiposEvento.AnyAsync(entidad => entidad.Categoria == categoria && entidad.Nombre == nombre &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public async Task<bool> AgregarAsync(TipoEvento entidad, CancellationToken cancellationToken)
    {
        context.TiposEvento.Add(entidad);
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
