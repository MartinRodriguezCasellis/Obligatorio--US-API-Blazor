using AplicacionBlazor.DTOs.Informe;
namespace AplicacionBlazor.Interfaces;

public interface IProblemasTratamientosApiService
{
    Task<ProblemasTratamientosDto> ConsultarAsync(int empresaId, ConsultaProblemasTratamientosDto consulta, CancellationToken ct = default);
}
