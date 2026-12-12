using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Responsable;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;

[ApiController]
[Route("api/establecimientos/{establecimientoId:int}/responsables")]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(409)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class EstablecimientoResponsablesController(IEstablecimientoResponsableService service,
    ILogger<EstablecimientoResponsablesController> logger) : AccesoControllerBase(logger)
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ResponsableDto>>(200)]
    public Task<IActionResult> Listar([Range(1, int.MaxValue)] int establecimientoId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarAsync(establecimientoId, ct)), ct);

    [HttpGet("~/api/establecimientos/{establecimientoId:int}/responsables-disponibles")]
    [ProducesResponseType<IReadOnlyList<ResponsableDisponibleDto>>(200)]
    public Task<IActionResult> ListarDisponibles([Range(1, int.MaxValue)] int establecimientoId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarDisponiblesAsync(establecimientoId, ct)), ct);

    [HttpPost]
    [ProducesResponseType<AsignacionResponsableDto>(201)]
    [ProducesResponseType<AsignacionResponsableDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public Task<IActionResult> Asignar([Range(1, int.MaxValue)] int establecimientoId, [FromBody] AsignarResponsableDto dto, CancellationToken ct) =>
        EjecutarAsync(async () =>
        {
            var dato = await service.AsignarAsync(establecimientoId, dto, ct);
            return dato.Resultado == "Creada"
                ? CreatedAtAction(nameof(Listar), new { establecimientoId }, dato)
                : Ok(dato);
        }, ct);

    [HttpDelete("{usuarioId:int}")]
    [ProducesResponseType(204)]
    public Task<IActionResult> Retirar([Range(1, int.MaxValue)] int establecimientoId,
        [Range(1, int.MaxValue)] int usuarioId, CancellationToken ct) =>
        EjecutarAsync(async () => { await service.RetirarAsync(establecimientoId, usuarioId, ct); return NoContent(); }, ct);
}
