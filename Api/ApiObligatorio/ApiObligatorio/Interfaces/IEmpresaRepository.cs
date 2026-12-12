using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IEmpresaRepository
{
    Task<IReadOnlyList<Empresa>> ListarActivasAsync(CancellationToken cancellationToken);
    Task<Empresa?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task AgregarAsync(Empresa empresa, CancellationToken cancellationToken);
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
