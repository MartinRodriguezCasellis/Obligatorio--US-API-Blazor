using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using ApiObligatorio.DTOs.TipoTarea;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/tipos-tarea")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class TiposTareaController(ITipoTareaService service, ILogger<TiposTareaController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista los registros activos del catálogo común.")]
    [ProducesResponseType<IReadOnlyList<TipoTareaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TipoTareaDto>>> Listar(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.ListarAsync(cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Tipo de tarea no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar tipo de tarea.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta el catálogo por id, incluidos registros inactivos.")]
    [ProducesResponseType<TipoTareaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TipoTareaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = await service.ObtenerPorIdAsync(id, cancellationToken);
            return entidad is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Tipo de tarea no encontrado.")
                : Ok(entidad);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Tipo de tarea no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar tipo de tarea.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpPost]
    [EndpointSummary("Crea un tipo de tarea activo, sin asignación a una empresa.")]
    [ProducesResponseType<TipoTareaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TipoTareaDto>> Crear([FromBody] CrearTipoTareaDto dto, CancellationToken cancellationToken)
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
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Tipo de tarea no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear tipo de tarea.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica el nombre y conserva Id, Activo y el código estable.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarTipoTareaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await service.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Tipo de tarea no encontrado.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Tipo de tarea no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar tipo de tarea.");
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
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Tipo de tarea no encontrado.");
        }
        catch (ConflictoCatalogoException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Tipo de tarea no encontrado."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja tipo de tarea.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
