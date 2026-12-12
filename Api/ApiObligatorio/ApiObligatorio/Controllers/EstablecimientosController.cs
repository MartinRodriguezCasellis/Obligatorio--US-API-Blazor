using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using ApiObligatorio.Exceptions;
using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Establecimiento;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/establecimientos")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class EstablecimientosController(
    IEstablecimientoService establecimientoService, ILogger<EstablecimientosController> logger) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Crea un establecimiento en una empresa existente y activa.")]
    [ProducesResponseType<EstablecimientoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EstablecimientoDto>> Crear(
        [FromBody] CrearEstablecimientoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var establecimiento = await establecimientoService.CrearAsync(dto, cancellationToken);
            if (establecimiento is null)
            {
                ModelState.AddModelError(nameof(dto.EmpresaId), "La empresa indicada no existe o está inactiva.");
                return ValidationProblem(ModelState);
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = establecimiento.Id }, establecimiento);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Establecimiento no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear un establecimiento en la empresa {EmpresaId}.", dto.EmpresaId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet]
    [EndpointSummary("Lista únicamente los establecimientos activos de la empresa indicada.")]
    [ProducesResponseType<IReadOnlyList<EstablecimientoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<EstablecimientoDto>>> Listar(
        [FromQuery, BindRequired, Range(1, int.MaxValue, ErrorMessage = "EmpresaId es obligatorio y debe ser positivo.")]
        int empresaId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await establecimientoService.ListarAsync(empresaId, cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Establecimiento no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar establecimientos de la empresa {EmpresaId}.", empresaId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta un establecimiento por id, incluso si está inactivo.")]
    [ProducesResponseType<EstablecimientoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstablecimientoDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var establecimiento = await establecimientoService.ObtenerPorIdAsync(id, cancellationToken);
            return establecimiento is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Establecimiento no encontrado.")
                : Ok(establecimiento);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Establecimiento no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar el establecimiento {EstablecimientoId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica los datos del establecimiento conservando EmpresaId y Activo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id, [FromBody] ActualizarEstablecimientoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await establecimientoService.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Establecimiento no encontrado.");
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Establecimiento no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar el establecimiento {EstablecimientoId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica un establecimiento sin eliminar su fila.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await establecimientoService.DarDeBajaAsync(id, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Establecimiento no encontrado.");
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Establecimiento no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja el establecimiento {EstablecimientoId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
