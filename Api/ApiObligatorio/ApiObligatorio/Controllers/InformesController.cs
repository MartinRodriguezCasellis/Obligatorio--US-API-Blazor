using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/informes")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class InformesController(IHistoriaCampaniaService service, ICostosProduccionService costos,
    IProblemasTratamientosService problemas,
    ILogger<InformesController> logger)
    : AccesoControllerBase(logger)
{
    [HttpGet("campanias/{campaniaId:int}/historia")]
    [ProducesResponseType<HistoriaCampaniaDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Historia([Range(1, int.MaxValue)] int campaniaId,
        [FromQuery] ConsultaHistoriaDto consulta, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ConsultarAsync(campaniaId, consulta, ct)), ct);

    [HttpGet("campanias/{campaniaId:int}/costos-produccion")]
    [EndpointSummary("Consulta costos conocidos, producción consolidada y estados de cultivos de una campaña.")]
    [ProducesResponseType<CostosProduccionDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> CostosProduccion([Range(1, int.MaxValue)] int campaniaId,
        [FromQuery] ConsultaCostosProduccionDto consulta, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await costos.ConsultarAsync(campaniaId, consulta, ct)), ct);
    [HttpGet("empresas/{empresaId:int}/problemas-tratamientos")]
    [EndpointSummary("Frecuencia de eventos por ocurrencia y resultados de sus tratamientos hasta un corte explícito.")]
    [ProducesResponseType<ProblemasTratamientosDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> ProblemasTratamientos([Range(1, int.MaxValue)] int empresaId,
        [FromQuery] ConsultaProblemasTratamientosDto consulta, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await problemas.ConsultarAsync(empresaId, consulta, ct)), ct);
}
