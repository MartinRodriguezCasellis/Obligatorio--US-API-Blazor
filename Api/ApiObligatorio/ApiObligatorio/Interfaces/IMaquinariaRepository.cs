using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IMaquinariaRepository
{
    Task<IReadOnlyList<Maquinaria>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken);
    Task<Maquinaria?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteClaveAsync(int empresaId, string identificacion, int? exceptoId, CancellationToken cancellationToken);
    Task<bool> AgregarAsync(Maquinaria entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
