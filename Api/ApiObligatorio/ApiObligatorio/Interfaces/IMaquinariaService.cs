using ApiObligatorio.DTOs.Maquinaria;

namespace ApiObligatorio.Interfaces;

public interface IMaquinariaService
{
    Task<IReadOnlyList<MaquinariaDto>> ListarAsync(int empresaId, CancellationToken cancellationToken);
    Task<MaquinariaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<MaquinariaDto?> CrearAsync(CrearMaquinariaDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarMaquinariaDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
