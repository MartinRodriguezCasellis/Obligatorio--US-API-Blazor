using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class ContratistaRepository(SigaDbContext context) : IContratistaRepository
{
    public async Task<IReadOnlyList<Contratista>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken) =>
        await context.Contratistas.AsNoTracking()
            .Where(entidad => entidad.EmpresaId == empresaId && entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<Contratista?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Contratistas.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> ExisteClaveAsync(int empresaId, string identificacion, int? exceptoId, CancellationToken cancellationToken) =>
        context.Contratistas.AnyAsync(entidad => entidad.EmpresaId == empresaId &&
            entidad.DocumentoORut == identificacion &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public async Task<bool> AgregarAsync(Contratista entidad, CancellationToken cancellationToken)
    {
        context.Contratistas.Add(entidad);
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
