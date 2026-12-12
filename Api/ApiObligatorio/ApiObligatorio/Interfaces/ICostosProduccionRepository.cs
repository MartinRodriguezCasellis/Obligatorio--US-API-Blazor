using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface ICostosProduccionRepository
{
    Task<CostosProduccionDto> ConsultarAsync(ContextoHistoriaDto contexto, ConsultaCostosProduccionDto consulta, CancellationToken ct);
}
