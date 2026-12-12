using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface IHistoriaCampaniaRepository
{
    Task<ContextoHistoriaDto?> ContextoAsync(int campaniaId, CancellationToken ct);
    Task<bool> ContieneEventoAsync(int campaniaId, int eventoId, CancellationToken ct);
    Task<bool> ContieneTareaAsync(int campaniaId, int tareaId, int? eventoId, CancellationToken ct);
    Task<HistoriaCampaniaDto> ConsultarAsync(ContextoHistoriaDto contexto, ConsultaHistoriaDto consulta, CancellationToken ct);
}
