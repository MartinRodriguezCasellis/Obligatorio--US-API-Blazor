using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface ITipoEventoRepository
{
    Task<IReadOnlyList<TipoEvento>> ListarActivosAsync(CancellationToken cancellationToken);
    Task<TipoEvento?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> TieneEventosAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteNombreEnCategoriaAsync(string categoria, string nombre, int? exceptoId, CancellationToken cancellationToken);
    Task<bool> AgregarAsync(TipoEvento entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
