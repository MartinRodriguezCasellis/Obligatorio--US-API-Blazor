using ApiObligatorio.DTOs.Cosecha;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/tareas/{tareaId:int}/cosecha")]
[ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403), ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(409), ProducesResponseType<ProblemDetails>(500)]
public sealed class CosechasController(ICosechaService service, ILogger<CosechasController> logger) : AccesoControllerBase(logger)
{
    [HttpGet, ProducesResponseType<CosechaDto>(200)]
    public Task<IActionResult> Obtener(int tareaId, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerAsync(tareaId, ct);
        return dto is null ? Problem(statusCode: 404, title: "Detalle de cosecha no encontrado.") : Ok(dto);
    }, ct);
    [HttpPut, ProducesResponseType<CosechaDto>(201), ProducesResponseType(204)]
    public Task<IActionResult> Preparar(int tareaId, [FromBody] PrepararCosechaDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var r = await service.PrepararAsync(tareaId, dto, ct);
        return r.Creado ? CreatedAtAction(nameof(Obtener), new { tareaId }, r.Dto) : NoContent();
    }, ct);
    [HttpPost("finalizar"), ProducesResponseType(204)]
    public Task<IActionResult> Finalizar(int tareaId, [FromBody] FinalizarCosechaDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => { await service.FinalizarAsync(tareaId, dto, ct); return NoContent(); }, ct);
}
