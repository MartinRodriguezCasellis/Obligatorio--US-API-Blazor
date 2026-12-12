using ApiObligatorio.DTOs.Campania;

namespace ApiObligatorio.Interfaces;

public interface ICampaniaService
{
    Task<CampaniaDto> CrearAsync(CrearCampaniaDto dto, CancellationToken cancellationToken);
    Task<IReadOnlyList<CampaniaDto>> ListarAsync(int empresaId, int? potreroId, CancellationToken cancellationToken);
    Task<CampaniaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<CampaniaCultivoDto?> AgregarCultivoAsync(int id, AgregarCultivoCampaniaDto dto, CancellationToken cancellationToken);
}

