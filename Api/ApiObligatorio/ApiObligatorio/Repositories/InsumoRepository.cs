using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class InsumoRepository(SigaDbContext context) : IInsumoRepository
{
    public async Task<IReadOnlyList<Insumo>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken) =>
        await context.Insumos.AsNoTracking()
            .Where(entidad => entidad.EmpresaId == empresaId && entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<Insumo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Insumos.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> ExisteClaveAsync(int empresaId, string nombre, string unidadMedida, int? exceptoId, CancellationToken cancellationToken) =>
        context.Insumos.AnyAsync(entidad => entidad.EmpresaId == empresaId &&
            entidad.Nombre == nombre && entidad.UnidadMedida == unidadMedida &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public Task<bool> TieneUsosAsync(int id, CancellationToken cancellationToken) =>
        context.TareasInsumos.AnyAsync(uso => uso.InsumoId == id, cancellationToken);

    public async Task<bool> AgregarAsync(Insumo entidad, CancellationToken cancellationToken)
    {
        context.Insumos.Add(entidad);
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
