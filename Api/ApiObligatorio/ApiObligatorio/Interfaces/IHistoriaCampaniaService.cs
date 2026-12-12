using ApiObligatorio.DTOs.Informe;
namespace ApiObligatorio.Interfaces;

public interface IHistoriaCampaniaService
{
    Task<HistoriaCampaniaDto> ConsultarAsync(int campaniaId, ConsultaHistoriaDto consulta, CancellationToken ct);
}
