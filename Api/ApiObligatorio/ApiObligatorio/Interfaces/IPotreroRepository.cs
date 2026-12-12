using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IPotreroRepository
{
    Task<IReadOnlyList<Potrero>> ListarActivosPorEstablecimientoAsync(
        int establecimientoId, CancellationToken cancellationToken);
    Task<Potrero?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task AgregarAsync(Potrero potrero, CancellationToken cancellationToken);
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
