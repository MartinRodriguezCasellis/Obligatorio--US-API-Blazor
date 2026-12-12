using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace ApiObligatorio.Repositories;

public sealed class MaquinariaRepository(SigaDbContext context) : IMaquinariaRepository
{
    public async Task<IReadOnlyList<Maquinaria>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken) =>
        await context.Maquinarias.AsNoTracking()
            .Where(entidad => entidad.EmpresaId == empresaId && entidad.Activo)
            .OrderBy(entidad => entidad.Id).ToListAsync(cancellationToken);

    public Task<Maquinaria?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Maquinarias.SingleOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);

    public Task<bool> ExisteClaveAsync(int empresaId, string identificacion, int? exceptoId, CancellationToken cancellationToken) =>
        context.Maquinarias.AnyAsync(entidad => entidad.EmpresaId == empresaId &&
            entidad.Identificacion == identificacion &&
            (!exceptoId.HasValue || entidad.Id != exceptoId.Value), cancellationToken);

    public async Task<bool> AgregarAsync(Maquinaria entidad, CancellationToken cancellationToken)
    {
        context.Maquinarias.Add(entidad);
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
