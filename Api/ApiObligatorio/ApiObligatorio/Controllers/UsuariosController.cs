using ApiObligatorio.DTOs.Usuarios;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;
[ApiController]
[Route("api/usuarios")]
[Authorize(Policy = RolesSiga.RestablecerContrasena)]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class UsuariosController(IAuthService service, ILogger<UsuariosController> logger) : AccesoControllerBase(logger)
{
    [HttpPatch("{usuarioId:int}/contrasena")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> RestablecerContrasena(int usuarioId, [FromBody] RestablecerContrasenaDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.RestablecerContrasenaAsync(usuarioId, dto, ct)
            ? NoContent() : Problem(statusCode: 404, title: "Usuario no encontrado."), ct);
}
