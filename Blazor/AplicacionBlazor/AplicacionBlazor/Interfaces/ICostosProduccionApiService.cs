using AplicacionBlazor.DTOs.Informe;
namespace AplicacionBlazor.Interfaces;

public interface ICostosProduccionApiService
{
    Task<CostosProduccionDto> ConsultarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId,
        ConsultaCostosProduccionDto consulta, CancellationToken ct = default);
}
