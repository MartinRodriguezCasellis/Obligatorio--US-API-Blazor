using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Evento;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/eventos")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class EventosController(IEventoService service, ILogger<EventosController> logger) : AccesoControllerBase(logger)
{
    [HttpPost, ProducesResponseType<EventoDto>(201), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Crear([FromBody] CrearEventoDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var creado = await service.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }, ct);

    [HttpGet, ProducesResponseType<IReadOnlyList<EventoDto>>(200), ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Listar([FromQuery, BindRequired, Range(1, int.MaxValue)] int empresaId,
        [FromQuery, Range(1, int.MaxValue)] int? campaniaId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarAsync(empresaId, campaniaId, ct)), ct);
    [HttpGet("{id:int}"), ProducesResponseType<EventoDto>(200)]
    public Task<IActionResult> Obtener(int id, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerAsync(id, ct);
        return dto is null ? Problem(statusCode: 404, title: "Evento no encontrado.") : Ok(dto);
    }, ct);
    [HttpPut("{id:int}"), ProducesResponseType(204), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Actualizar(int id, [FromBody] ActualizarEventoDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.ActualizarAsync(id, dto, ct) ? NoContent() : Problem(statusCode: 404, title: "Evento no encontrado."), ct);
    [HttpDelete("{id:int}"), ProducesResponseType(204), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> DarDeBaja(int id, CancellationToken ct) =>
        EjecutarAsync(async () => await service.DarDeBajaAsync(id, ct) ? NoContent() : Problem(statusCode: 404, title: "Evento no encontrado."), ct);
}
