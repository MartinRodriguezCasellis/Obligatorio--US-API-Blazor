using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface ITipoTareaRepository
{
    Task<IReadOnlyList<TipoTarea>> ListarActivosAsync(CancellationToken cancellationToken);
    Task<TipoTarea?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken);
    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken);

    Task<bool> AgregarAsync(TipoTarea entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
