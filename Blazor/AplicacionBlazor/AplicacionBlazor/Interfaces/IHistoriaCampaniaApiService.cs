using AplicacionBlazor.DTOs.Informe;
namespace AplicacionBlazor.Interfaces;

public interface IHistoriaCampaniaApiService
{
    Task<HistoriaCampaniaDto> ConsultarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId,
        ConsultaHistoriaDto consulta, CancellationToken ct = default);
}
