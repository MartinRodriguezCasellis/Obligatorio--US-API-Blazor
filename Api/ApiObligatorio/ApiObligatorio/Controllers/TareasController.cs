using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Tarea;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/tareas")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class TareasController(ITareaService service, ILogger<TareasController> logger) : AccesoControllerBase(logger)
{
    [HttpPost, ProducesResponseType<TareaDto>(201), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Crear([FromBody] CrearTareaDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var creado = await service.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }, ct);
    [HttpGet, ProducesResponseType<IReadOnlyList<TareaDto>>(200), ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Listar([FromQuery, BindRequired, Range(1, int.MaxValue)] int empresaId,
        [FromQuery, Range(1, int.MaxValue)] int? campaniaId, [FromQuery, Range(1, int.MaxValue)] int? eventoOrigenId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarAsync(empresaId, campaniaId, eventoOrigenId, ct)), ct);
    [HttpGet("{id:int}"), ProducesResponseType<TareaDto>(200)]
    public Task<IActionResult> Obtener(int id, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerAsync(id, ct);
        return dto is null ? Problem(statusCode: 404, title: "Tarea no encontrada.") : Ok(dto);
    }, ct);
    [HttpPut("{id:int}"), ProducesResponseType(204), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Actualizar(int id, [FromBody] ActualizarTareaDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.ActualizarAsync(id, dto, ct) ? NoContent() : Problem(statusCode: 404, title: "Tarea no encontrada."), ct);
    [HttpDelete("{id:int}"), ProducesResponseType(204), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> DarDeBaja(int id, CancellationToken ct) =>
        EjecutarAsync(async () => await service.DarDeBajaAsync(id, ct) ? NoContent() : Problem(statusCode: 404, title: "Tarea no encontrada."), ct);
    [HttpPost("{id:int}/finalizar"), ProducesResponseType(204), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Finalizar(int id, CancellationToken ct) => EjecutarAsync(async () => { await service.FinalizarAsync(id, ct); return NoContent(); }, ct);
    [HttpPost("{id:int}/cancelar"), ProducesResponseType(204), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Cancelar(int id, [FromBody] CancelarTareaDto dto, CancellationToken ct) => EjecutarAsync(async () => { await service.CancelarAsync(id, dto, ct); return NoContent(); }, ct);
}
