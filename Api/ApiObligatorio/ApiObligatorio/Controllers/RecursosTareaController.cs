using ApiObligatorio.DTOs.RecursosTarea;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/tareas/{tareaId:int}")]
[ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403), ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(409), ProducesResponseType<ProblemDetails>(500)]
public sealed class RecursosTareaController(IRecursosTareaService service, ILogger<RecursosTareaController> logger) : AccesoControllerBase(logger)
{
    [HttpGet("insumos"), ProducesResponseType<IReadOnlyList<TareaInsumoDto>>(200)]
    public Task<IActionResult> ListarInsumos(int tareaId, CancellationToken ct) => EjecutarAsync(async () => Ok(await service.ListarInsumosAsync(tareaId, ct)), ct);
    [HttpGet("insumos/{insumoId:int}"), ProducesResponseType<TareaInsumoDto>(200)]
    public Task<IActionResult> ObtenerInsumo(int tareaId, int insumoId, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerInsumoAsync(tareaId, insumoId, ct); return dto is null ? Problem(statusCode: 404, title: "Uso de insumo no encontrado.") : Ok(dto);
    }, ct);
    [HttpPut("insumos/{insumoId:int}"), ProducesResponseType<TareaInsumoDto>(201), ProducesResponseType(204)]
    public Task<IActionResult> EstablecerInsumo(int tareaId, int insumoId, [FromBody] ActualizarTareaInsumoDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var r = await service.EstablecerInsumoAsync(tareaId, insumoId, dto, ct);
        return r.Creado ? CreatedAtAction(nameof(ObtenerInsumo), new { tareaId, insumoId }, r.Dto) : NoContent();
    }, ct);
    [HttpDelete("insumos/{insumoId:int}"), ProducesResponseType(204)]
    public Task<IActionResult> InactivarInsumo(int tareaId, int insumoId, CancellationToken ct) => EjecutarAsync(async () => { await service.InactivarInsumoAsync(tareaId, insumoId, ct); return NoContent(); }, ct);
    [HttpGet("maquinarias"), ProducesResponseType<IReadOnlyList<TareaMaquinariaDto>>(200)]
    public Task<IActionResult> ListarMaquinarias(int tareaId, CancellationToken ct) => EjecutarAsync(async () => Ok(await service.ListarMaquinariasAsync(tareaId, ct)), ct);
    [HttpGet("maquinarias/{maquinariaId:int}"), ProducesResponseType<TareaMaquinariaDto>(200)]
    public Task<IActionResult> ObtenerMaquinaria(int tareaId, int maquinariaId, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerMaquinariaAsync(tareaId, maquinariaId, ct); return dto is null ? Problem(statusCode: 404, title: "Uso de maquinaria no encontrado.") : Ok(dto);
    }, ct);
    [HttpPut("maquinarias/{maquinariaId:int}"), ProducesResponseType<TareaMaquinariaDto>(201), ProducesResponseType(204)]
    public Task<IActionResult> EstablecerMaquinaria(int tareaId, int maquinariaId, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var r = await service.EstablecerMaquinariaAsync(tareaId, maquinariaId, ct);
        return r.Creado ? CreatedAtAction(nameof(ObtenerMaquinaria), new { tareaId, maquinariaId }, r.Dto) : NoContent();
    }, ct);
    [HttpDelete("maquinarias/{maquinariaId:int}"), ProducesResponseType(204)]
    public Task<IActionResult> InactivarMaquinaria(int tareaId, int maquinariaId, CancellationToken ct) => EjecutarAsync(async () => { await service.InactivarMaquinariaAsync(tareaId, maquinariaId, ct); return NoContent(); }, ct);
    [HttpPut("costo"), ProducesResponseType(204)]
    public Task<IActionResult> EstablecerCosto(int tareaId, [FromBody] ActualizarCostoTareaDto dto, CancellationToken ct) => EjecutarAsync(async () => { await service.EstablecerCostoAsync(tareaId, dto, ct); return NoContent(); }, ct);
}
