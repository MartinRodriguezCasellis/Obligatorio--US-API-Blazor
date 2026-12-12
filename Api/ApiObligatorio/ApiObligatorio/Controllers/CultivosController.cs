using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using ApiObligatorio.DTOs.Cultivo;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/cultivos")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class CultivosController(ICultivoService service, ILogger<CultivosController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista los registros activos del catálogo común.")]
    [ProducesResponseType<IReadOnlyList<CultivoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CultivoDto>>> Listar(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.ListarAsync(cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Cultivo no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar cultivo.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta el catálogo por id, incluidos registros inactivos.")]
    [ProducesResponseType<CultivoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CultivoDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = await service.ObtenerPorIdAsync(id, cancellationToken);
            return entidad is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Cultivo no encontrado.")
                : Ok(entidad);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Cultivo no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar cultivo.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpPost]
    [EndpointSummary("Crea un cultivo activo, sin asignación a una empresa.")]
    [ProducesResponseType<CultivoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CultivoDto>> Crear([FromBody] CrearCultivoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = await service.CrearAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = entidad.Id }, entidad);
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Cultivo no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear cultivo.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica el nombre y conserva Id, Activo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarCultivoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await service.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Cultivo no encontrado.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Cultivo no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar cultivo.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica conservando el registro y sus referencias históricas.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await service.DarDeBajaAsync(id, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Cultivo no encontrado.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Cultivo no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja cultivo.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
