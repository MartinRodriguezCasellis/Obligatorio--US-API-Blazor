using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface ICostosProduccionService
{
    Task<CostosProduccionDto> ConsultarAsync(int campaniaId, ConsultaCostosProduccionDto consulta, CancellationToken ct);
}
