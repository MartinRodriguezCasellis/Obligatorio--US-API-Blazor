using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface IInsumoRepository
{
    Task<IReadOnlyList<Insumo>> ListarActivosPorEmpresaAsync(int empresaId, CancellationToken cancellationToken);
    Task<Insumo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteClaveAsync(int empresaId, string nombre, string unidadMedida, int? exceptoId, CancellationToken cancellationToken);
    Task<bool> TieneUsosAsync(int id, CancellationToken cancellationToken);
    Task<bool> AgregarAsync(Insumo entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
