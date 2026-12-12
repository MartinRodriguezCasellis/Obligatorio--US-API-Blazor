using ApiObligatorio.DTOs.Auth;
using ApiObligatorio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace ApiObligatorio.Controllers;
[ApiController]
[Route("api/auth")]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class AuthController(IAuthService service, ILogger<AuthController> logger) : AccesoControllerBase(logger)
{
    [AllowAnonymous, HttpPost("login"), EnableRateLimiting("login")]
    [ProducesResponseType<LoginRespuestaDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(429)]
    public Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct) =>
        EjecutarAsync(async () =>
        {
            var resultado = await service.LoginAsync(dto, ct);
            return resultado is null ? Problem(statusCode: 401, title: "Credenciales inválidas.") : Ok(resultado);
        }, ct);
    [Authorize, HttpGet("me")]
    [ProducesResponseType<MiAccesoDto>(200)]
    public Task<IActionResult> Me(CancellationToken ct) => EjecutarAsync(async () => Ok(await service.MeAsync(ct)), ct);
    [Authorize, HttpPost("cambiar-contrasena")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> CambiarContrasena([FromBody] CambiarContrasenaDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.CambiarContrasenaAsync(dto, ct)
            ? NoContent() : Problem(statusCode: 400, title: "La contraseña actual no es correcta."), ct);
}

