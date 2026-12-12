using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using ApiObligatorio.Exceptions;
using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Potrero;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/potreros")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class PotrerosController(IPotreroService potreroService, ILogger<PotrerosController> logger) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Crea un potrero en un establecimiento existente y activo.")]
    [ProducesResponseType<PotreroDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PotreroDto>> Crear([FromBody] CrearPotreroDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var potrero = await potreroService.CrearAsync(dto, cancellationToken);
            if (potrero is null)
            {
                ModelState.AddModelError(nameof(dto.EstablecimientoId), "El establecimiento indicado no existe o está inactivo.");
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = potrero.Id }, potrero);
        }
        catch (ValidationException error) when (error.ValidationResult.MemberNames.Contains(nameof(dto.LimitesGeoJson)))
        {
            ModelState.AddModelError(nameof(dto.LimitesGeoJson), error.Message);
            return ValidationProblem(ModelState);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Potrero no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear un potrero en el establecimiento {EstablecimientoId}.", dto.EstablecimientoId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet]
    [EndpointSummary("Lista los potreros activos del establecimiento indicado.")]
    [ProducesResponseType<IReadOnlyList<PotreroDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PotreroDto>>> Listar(
        [FromQuery, BindRequired, Range(1, int.MaxValue, ErrorMessage = "EstablecimientoId es obligatorio y debe ser positivo.")]
        int establecimientoId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await potreroService.ListarAsync(establecimientoId, cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Potrero no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar potreros del establecimiento {EstablecimientoId}.", establecimientoId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta un potrero por id, incluso si está inactivo.")]
    [ProducesResponseType<PotreroDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PotreroDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var potrero = await potreroService.ObtenerPorIdAsync(id, cancellationToken);
            return potrero is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Potrero no encontrado.")
                : Ok(potrero);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Potrero no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar el potrero {PotreroId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica un potrero conservando EstablecimientoId y Activo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarPotreroDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await potreroService.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Potrero no encontrado.");
        }
        catch (ValidationException error) when (error.ValidationResult.MemberNames.Contains(nameof(dto.LimitesGeoJson)))
        {
            ModelState.AddModelError(nameof(dto.LimitesGeoJson), error.Message);
            return ValidationProblem(ModelState);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Potrero no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar el potrero {PotreroId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica un potrero sin eliminar su fila.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await potreroService.DarDeBajaAsync(id, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Potrero no encontrado.");
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Potrero no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja el potrero {PotreroId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
