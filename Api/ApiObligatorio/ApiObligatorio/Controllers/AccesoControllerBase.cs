using System.ComponentModel.DataAnnotations;
using ApiObligatorio.Exceptions;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;
public abstract class AccesoControllerBase(ILogger logger) : ControllerBase
{
    protected async Task<IActionResult> EjecutarAsync(Func<Task<IActionResult>> accion, CancellationToken ct)
    {
        try { return await accion(); }
        catch (ValidationException e)
        {
            foreach (var campo in e.ValidationResult.MemberNames) ModelState.AddModelError(campo, e.Message);
            return ValidationProblem(ModelState);
        }
        catch (AccesoDenegadoException) { return Forbid(); }
        catch (RecursoNoDisponibleException) { return Problem(statusCode: 404, title: "Recurso no encontrado."); }
        catch (IdentidadNoDisponibleException) { return Problem(statusCode: 401, title: "Autenticación requerida."); }
        catch (ConflictoAccesoException e) { return Problem(statusCode: 409, title: e.Message); }
        catch (Exception e) when (e is ConflictoPersistenciaAccesoException or ConflictoPersistenciaCampaniaException)
        { return Problem(statusCode: 409, title: "La operación entró en conflicto con otra escritura. Vuelva a intentar."); }
        catch (Exception e) when (e is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            logger.LogError(e, "Error inesperado en una operación de autenticación o accesos.");
            return Problem(statusCode: 500, title: "Ocurrió un error inesperado.");
        }
    }
}

