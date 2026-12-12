using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface IProblemasTratamientosService
{
    Task<ProblemasTratamientosDto> ConsultarAsync(int empresaId, ConsultaProblemasTratamientosDto consulta, CancellationToken ct);
}
