using ApiObligatorio.DTOs.Cosecha;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/campanias/{campaniaId:int}/cultivos/{campaniaCultivoId:int}/perdida")]
[ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403), ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(409), ProducesResponseType<ProblemDetails>(500)]
public sealed class PerdidasCultivoController(ICosechaService service, ILogger<PerdidasCultivoController> logger) : AccesoControllerBase(logger)
{
    [HttpPost, ProducesResponseType(204)]
    public Task<IActionResult> Declarar(int campaniaId, int campaniaCultivoId, [FromBody] PerderCultivoDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => { await service.DeclararPerdidaAsync(campaniaId, campaniaCultivoId, dto, ct); return NoContent(); }, ct);
}
