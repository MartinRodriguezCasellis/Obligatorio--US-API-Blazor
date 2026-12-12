using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IContratistaRepository
{
    Task<IReadOnlyList<Contratista>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken);
    Task<Contratista?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteClaveAsync(int empresaId, string identificacion, int? exceptoId, CancellationToken cancellationToken);
    Task<bool> AgregarAsync(Contratista entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
