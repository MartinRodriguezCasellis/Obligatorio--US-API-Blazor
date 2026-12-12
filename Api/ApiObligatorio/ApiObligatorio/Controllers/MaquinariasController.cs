using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Maquinaria;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/maquinarias")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class MaquinariasController(IMaquinariaService service, ILogger<MaquinariasController> logger) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Crea maquinaria en una empresa existente y activa.")]
    [ProducesResponseType<MaquinariaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaquinariaDto>> Crear([FromBody] CrearMaquinariaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = await service.CrearAsync(dto, cancellationToken);
            if (entidad is null)
            {
                ModelState.AddModelError(nameof(dto.EmpresaId), "La empresa indicada no existe o está inactiva.");
                return ValidationProblem(ModelState);
            }
            return CreatedAtAction(nameof(ObtenerPorId), new { id = entidad.Id }, entidad);
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Maquinaria no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear maquinaria.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet]
    [EndpointSummary("Lista únicamente los registros activos de la empresa indicada.")]
    [ProducesResponseType<IReadOnlyList<MaquinariaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MaquinariaDto>>> Listar(
        [FromQuery, BindRequired, Range(1, int.MaxValue, ErrorMessage = "EmpresaId es obligatorio y debe ser positivo.")]
        int empresaId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.ListarAsync(empresaId, cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Maquinaria no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar maquinaria.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta un registro por id, incluso si está inactivo.")]
    [ProducesResponseType<MaquinariaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaquinariaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = await service.ObtenerPorIdAsync(id, cancellationToken);
            return entidad is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Maquinaria no encontrada.")
                : Ok(entidad);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Maquinaria no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar maquinaria.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica los datos editables conservando EmpresaId, Id y Activo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarMaquinariaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await service.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Maquinaria no encontrada.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Maquinaria no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar maquinaria.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica conservando la fila y sus referencias históricas.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await service.DarDeBajaAsync(id, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Maquinaria no encontrada.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Maquinaria no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja maquinaria.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
