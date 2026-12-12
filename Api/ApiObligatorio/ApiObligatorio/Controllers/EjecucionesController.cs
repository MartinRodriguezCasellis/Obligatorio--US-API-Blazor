using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Ejecucion;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/ejecuciones")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class EjecucionesController(IEjecucionService service, ILogger<EjecucionesController> logger) : AccesoControllerBase(logger)
{
    [HttpGet("~/api/tareas/{tareaId:int}/ejecutores-disponibles")]
    [EndpointSummary("Lista las identidades que el usuario puede seleccionar al registrar una jornada de esta tarea.")]
    [ProducesResponseType<IReadOnlyList<EjecutorDisponibleDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> ListarEjecutoresDisponibles([Range(1, int.MaxValue)] int tareaId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarEjecutoresDisponiblesAsync(tareaId, ct)), ct);

    [HttpPost, ProducesResponseType<EjecucionDto>(201), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Crear([FromBody] CrearEjecucionDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var creado = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }, ct);
    [HttpGet, ProducesResponseType<IReadOnlyList<EjecucionDto>>(200), ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Listar([FromQuery, BindRequired, Range(1, int.MaxValue)] int empresaId, [FromQuery, Range(1, int.MaxValue)] int? tareaId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarAsync(empresaId, tareaId, ct)), ct);
    [HttpGet("{id:int}"), ProducesResponseType<EjecucionDto>(200)]
    public Task<IActionResult> Obtener(int id, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerAsync(id, ct); return dto is null ? Problem(statusCode: 404, title: "Jornada no encontrada.") : Ok(dto);
    }, ct);
    [HttpPut("{id:int}"), ProducesResponseType(204), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Actualizar(int id, [FromBody] ActualizarEjecucionDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.ActualizarAsync(id, dto, ct) ? NoContent() : Problem(statusCode: 404, title: "Jornada no encontrada."), ct);
    [HttpDelete("{id:int}"), ProducesResponseType(204), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> DarDeBaja(int id, CancellationToken ct) =>
        EjecutarAsync(async () => await service.DarDeBajaAsync(id, ct) ? NoContent() : Problem(statusCode: 404, title: "Jornada no encontrada."), ct);
}
