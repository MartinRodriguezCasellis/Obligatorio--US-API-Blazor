using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface ICultivoRepository
{
    Task<IReadOnlyList<Cultivo>> ListarActivosAsync(CancellationToken cancellationToken);
    Task<Cultivo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken);

    Task<bool> AgregarAsync(Cultivo entidad, CancellationToken cancellationToken);
    Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken);
}
