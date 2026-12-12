using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiObligatorio.Repositories;

public sealed class PotreroRepository(SigaDbContext context) : IPotreroRepository
{
    public async Task<IReadOnlyList<Potrero>> ListarActivosPorEstablecimientoAsync(
        int establecimientoId, CancellationToken cancellationToken)
    {
        return await context.Potreros
            .AsNoTracking()
            .Where(potrero => potrero.EstablecimientoId == establecimientoId && potrero.Activo)
            .OrderBy(potrero => potrero.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Potrero?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Potreros.SingleOrDefaultAsync(potrero => potrero.Id == id, cancellationToken);

    public async Task AgregarAsync(Potrero potrero, CancellationToken cancellationToken)
    {
        context.Potreros.Add(potrero);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
