using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiObligatorio.Repositories;

public sealed class EstablecimientoRepository(SigaDbContext context) : IEstablecimientoRepository
{
    public async Task<IReadOnlyList<Establecimiento>> ListarActivosPorEmpresaAsync(
        int empresaId, CancellationToken cancellationToken)
    {
        return await context.Establecimientos
            .AsNoTracking()
            .Where(establecimiento => establecimiento.EmpresaId == empresaId && establecimiento.Activo)
            .OrderBy(establecimiento => establecimiento.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Establecimiento?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.Establecimientos.SingleOrDefaultAsync(
            establecimiento => establecimiento.Id == id, cancellationToken);
    }

    public async Task AgregarAsync(Establecimiento establecimiento, CancellationToken cancellationToken)
    {
        context.Establecimientos.Add(establecimiento);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
