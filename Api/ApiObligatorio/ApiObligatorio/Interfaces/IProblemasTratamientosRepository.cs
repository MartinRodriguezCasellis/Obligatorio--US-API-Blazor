using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface IProblemasTratamientosRepository
{
    Task<ContextoProblemasDto?> ContextoAsync(int empresaId, ConsultaProblemasTratamientosDto consulta, CancellationToken ct);
    Task<bool> ContieneTratamientoAsync(ContextoProblemasDto contexto, DateTime inicio, DateTime fin, DateTime corte,
        int tareaId, CancellationToken ct);
    Task<ProblemasTratamientosDto> ConsultarAsync(ContextoProblemasDto contexto, ConsultaProblemasTratamientosDto consulta,
        DateTime inicio, DateTime fin, DateTime corte, CancellationToken ct);
}
