using Microsoft.AspNetCore.Authorization;
using ApiObligatorio.Security;
using ApiObligatorio.Exceptions;
using ApiObligatorio.DTOs.Empresa;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiObligatorio.Controllers;

[ApiController]
[Authorize]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[Route("api/empresas")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class EmpresasController(
    IEmpresaService empresaService, ILogger<EmpresasController> logger) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista las empresas activas.")]
    [ProducesResponseType<IReadOnlyList<EmpresaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EmpresaDto>>> Listar(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await empresaService.ListarAsync(cancellationToken));
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Empresa no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al listar empresas.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta una empresa por id, incluso si está inactiva.")]
    [ProducesResponseType<EmpresaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpresaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        try
        {
            var empresa = await empresaService.ObtenerPorIdAsync(id, cancellationToken);
            return empresa is null
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Empresa no encontrada.")
                : Ok(empresa);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Empresa no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al consultar la empresa {EmpresaId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [Authorize(Policy = RolesSiga.GeneralVigente)]
    [HttpPost]
    [EndpointSummary("Crea una empresa activa con un id generado por MySQL.")]
    [ProducesResponseType<EmpresaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmpresaDto>> Crear(
        [FromBody] CrearEmpresaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var empresa = await empresaService.CrearAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = empresa.Id }, empresa);
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Empresa no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al crear una empresa.");
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Modifica el nombre de una empresa sin cambiar Activo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id, [FromBody] ActualizarEmpresaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return await empresaService.ActualizarAsync(id, dto, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Empresa no encontrada.");
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Empresa no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al modificar la empresa {EmpresaId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Da de baja lógica una empresa conservando sus datos y relaciones.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await empresaService.DarDeBajaAsync(id, cancellationToken)
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: "Empresa no encontrada.");
        }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Empresa no encontrada."); }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoPersistenciaAccesoException) { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Error inesperado al dar de baja la empresa {EmpresaId}.", id);
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Ocurrió un error inesperado.");
        }
    }
}
