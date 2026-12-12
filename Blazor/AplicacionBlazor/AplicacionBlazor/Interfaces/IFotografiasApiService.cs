using AplicacionBlazor.DTOs.Fotografia;
namespace AplicacionBlazor.Interfaces;

public interface IFotografiasApiService
{
    Task<IReadOnlyList<FotografiaDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania,
        int? evento, int? tarea, int? jornada, CancellationToken ct = default);
}
