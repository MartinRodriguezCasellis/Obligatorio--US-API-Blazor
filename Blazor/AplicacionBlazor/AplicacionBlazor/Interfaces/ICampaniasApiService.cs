using AplicacionBlazor.DTOs.Campania;
namespace AplicacionBlazor.Interfaces;

public interface ICampaniasApiService
{
    Task<IReadOnlyList<CampaniaDto>> ListarAsync(int empresaId, int establecimientoId, int potreroId, CancellationToken ct = default);
    Task<CampaniaDto> ObtenerAsync(int empresaId, int establecimientoId, int potreroId, int id, CancellationToken ct = default);
    Task<CampaniaDto> CrearAsync(int empresaId, int establecimientoId, CrearCampaniaDto dto, CancellationToken ct = default);
    Task<CampaniaCultivoDto> AgregarCultivoAsync(int empresaId, int establecimientoId, int potreroId, int id, AgregarCultivoCampaniaDto dto, CancellationToken ct = default);
}
