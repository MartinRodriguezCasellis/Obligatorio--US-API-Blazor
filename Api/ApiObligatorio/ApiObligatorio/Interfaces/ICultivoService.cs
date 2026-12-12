using ApiObligatorio.DTOs.Cultivo;

namespace ApiObligatorio.Interfaces;

public interface ICultivoService
{
    Task<IReadOnlyList<CultivoDto>> ListarAsync(CancellationToken cancellationToken);
    Task<CultivoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<CultivoDto> CrearAsync(CrearCultivoDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarCultivoDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
