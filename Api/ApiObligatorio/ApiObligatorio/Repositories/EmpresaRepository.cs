using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiObligatorio.Repositories;

public sealed class EmpresaRepository(SigaDbContext context) : IEmpresaRepository
{
    public async Task<IReadOnlyList<Empresa>> ListarActivasAsync(CancellationToken cancellationToken)
    {
        return await context.Empresas
            .AsNoTracking()
            .Where(empresa => empresa.Activo)
            .OrderBy(empresa => empresa.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Empresa?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.Empresas.SingleOrDefaultAsync(empresa => empresa.Id == id, cancellationToken);
    }

    public async Task AgregarAsync(Empresa empresa, CancellationToken cancellationToken)
    {
        context.Empresas.Add(empresa);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
