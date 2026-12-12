using ApiObligatorio.Models;

namespace ApiObligatorio.Interfaces;

public interface ICampaniaRepository
{
    Task<ITransaccionCampania> IniciarTransaccionAsync(CancellationToken cancellationToken);
    Task BloquearPotreroAsync(int id, CancellationToken cancellationToken);
    Task<Potrero?> ObtenerContextoPotreroAsync(int id, CancellationToken cancellationToken);
    Task<Campania?> BloquearCampaniaAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Campania>> ListarValidasPorPotreroAsync(int potreroId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Cultivo>> ObtenerCultivosAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<IReadOnlyList<Campania>> ListarPorEmpresaAsync(int empresaId, int? potreroId, CancellationToken cancellationToken);
    Task<Campania?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    void Agregar(Campania campania);
    void AgregarCultivo(CampaniaCultivo cultivo);
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}

