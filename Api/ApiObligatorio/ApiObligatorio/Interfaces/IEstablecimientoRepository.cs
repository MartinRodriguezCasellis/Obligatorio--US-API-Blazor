using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IEstablecimientoRepository
{
    Task<IReadOnlyList<Establecimiento>> ListarActivosPorEmpresaAsync(
        int empresaId, CancellationToken cancellationToken);
    Task<Establecimiento?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task AgregarAsync(Establecimiento establecimiento, CancellationToken cancellationToken);
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
