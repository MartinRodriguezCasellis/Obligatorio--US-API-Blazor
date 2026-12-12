using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Fotografia;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ApiObligatorio.Controllers;

[ApiController, Authorize, Route("api/fotografias")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class FotografiasController(IFotografiaService service, ILogger<FotografiasController> logger) : AccesoControllerBase(logger)
{
    [HttpPost, Consumes("multipart/form-data"), RequestSizeLimit(12 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 12 * 1024 * 1024)]
    [ProducesResponseType<FotografiaDto>(201), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409), ProducesResponseType<ProblemDetails>(413)]
    public Task<IActionResult> Crear([FromForm] CrearFotografiaDto dto, CancellationToken ct) => EjecutarAsync(async () =>
    {
        try
        {
            var creado = await service.CrearAsync(dto, ct);
            return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
        }
        catch (LimiteFotografiaException) { return Problem(statusCode: 413, title: "La fotografía supera el máximo de 10 MiB."); }
    }, ct);
    [HttpGet, ProducesResponseType<IReadOnlyList<FotografiaDto>>(200), ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Listar([FromQuery, BindRequired, Range(1, int.MaxValue)] int empresaId,
        [FromQuery, Range(1, int.MaxValue)] int? eventoId, [FromQuery, Range(1, int.MaxValue)] int? ejecucionTareaId,
        [FromQuery] bool incluirInactivas, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarAsync(empresaId, eventoId, ejecucionTareaId, incluirInactivas, ct)), ct);
    [HttpGet("{id:int}"), ProducesResponseType<FotografiaDto>(200)]
    public Task<IActionResult> Obtener(int id, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var dto = await service.ObtenerAsync(id, ct);
        return dto is null ? Problem(statusCode: 404, title: "Fotografía no encontrada.") : Ok(dto);
    }, ct);
    [HttpGet("{id:int}/archivo"), ProducesResponseType(typeof(byte[]), 200, "image/jpeg", "image/png")]
    public Task<IActionResult> Descargar(int id, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var archivo = await service.DescargarAsync(id, ct);
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(archivo.Contenido, archivo.TipoContenido, archivo.Nombre);
    }, ct);
    [HttpDelete("{id:int}"), ProducesResponseType(204), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> DarDeBaja(int id, CancellationToken ct) =>
        EjecutarAsync(async () => await service.DarDeBajaAsync(id, ct) ? NoContent() : Problem(statusCode: 404, title: "Fotografía no encontrada."), ct);
}
