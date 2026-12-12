using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Campania;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/campanias")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class CampaniasController(ICampaniaService service, ILogger<CampaniasController> logger) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Abre una campaña con cultivos previstos desde la preparación del terreno.")]
    [ProducesResponseType<CampaniaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampaniaDto>> Crear([FromBody] CrearCampaniaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var campania = await service.CrearAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = campania.Id }, campania);
        }
        catch (ValidationException error)
        {
            return ErrorValidacion(error);
        }
        catch (ConflictoCampaniaException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Campaña no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al abrir una campaña en el potrero {PotreroId}.", dto.PotreroId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet]
    [EndpointSummary("Lista campañas activas de una empresa, abiertas o finalizadas, con filtro opcional por potrero.")]
    [ProducesResponseType<IReadOnlyList<CampaniaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CampaniaDto>>> Listar(
        [FromQuery, BindRequired, Range(1, int.MaxValue)] int empresaId,
        [FromQuery, Range(1, int.MaxValue)] int? potreroId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.ListarAsync(empresaId, potreroId, cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Campaña no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar campañas de la empresa {EmpresaId}.", empresaId);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta una campaña y todos sus cultivos, incluidos finalizados o inactivos.")]
    [ProducesResponseType<CampaniaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CampaniaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var campania = await service.ObtenerPorIdAsync(id, cancellationToken);
            return campania is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Campaña no encontrada.")
                : Ok(campania);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Campaña no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar la campaña {CampaniaId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpPost("{id:int}/cultivos")]
    [EndpointSummary("Agrega un cultivo previsto a una campaña activa y abierta con algún cultivo EnCurso.")]
    [ProducesResponseType<CampaniaCultivoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CampaniaCultivoDto>> AgregarCultivo(
        int id, [FromBody] AgregarCultivoCampaniaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var cultivo = await service.AgregarCultivoAsync(id, dto, cancellationToken);
            return cultivo is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Campaña no encontrada.")
                : CreatedAtAction(nameof(ObtenerPorId), new { id }, cultivo);
        }
        catch (ValidationException error)
        {
            return ErrorValidacion(error);
        }
        catch (ConflictoCampaniaException error)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error.Message);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Campaña no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al agregar un cultivo previsto a la campaña {CampaniaId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    private ActionResult ErrorValidacion(ValidationException error)
    {
        foreach (var campo in error.ValidationResult.MemberNames)
            ModelState.AddModelError(campo, error.Message);
        return ValidationProblem(ModelState);
    }
}

