using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Usuarios;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ApiObligatorio.Controllers;
[ApiController]
[Route("api/empresas/{empresaId:int}/usuarios")]
[Authorize(Policy = RolesSiga.AdministrarUsuarios)]
[ProducesResponseType<ProblemDetails>(401)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class UsuariosEmpresaController(IUsuariosEmpresaService service, ILogger<UsuariosEmpresaController> logger) : AccesoControllerBase(logger)
{
    [HttpPost]
    [ProducesResponseType<IncorporacionUsuarioDto>(201)]
    [ProducesResponseType<IncorporacionUsuarioDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> Incorporar([Range(1, int.MaxValue)] int empresaId, [FromBody] IncorporarUsuarioDto dto, CancellationToken ct) =>
        EjecutarAsync(async () =>
        {
            var resultado = await service.IncorporarAsync(empresaId, dto, ct);
            return resultado.Resultado == "Creada"
                ? CreatedAtAction(nameof(Obtener), new { empresaId, usuarioId = resultado.UsuarioId }, resultado)
                : Ok(resultado);
        }, ct);
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UsuarioEmpresaDto>>(200)]
    public Task<IActionResult> Listar(int empresaId, CancellationToken ct) => EjecutarAsync(async () => Ok(await service.ListarAsync(empresaId, ct)), ct);
    [HttpGet("roles-asignables")]
    [EndpointSummary("Lista los roles empresariales activos que se pueden asignar en esta empresa.")]
    [ProducesResponseType<IReadOnlyList<RolAsignableDto>>(200)]
    public Task<IActionResult> ListarRolesAsignables(int empresaId, CancellationToken ct) =>
        EjecutarAsync(async () => Ok(await service.ListarRolesAsignablesAsync(empresaId, ct)), ct);
    [HttpGet("{usuarioId:int}")]
    [ProducesResponseType<UsuarioEmpresaDto>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public Task<IActionResult> Obtener(int empresaId, int usuarioId, CancellationToken ct) => EjecutarAsync(async () =>
    {
        var usuario = await service.ObtenerAsync(empresaId, usuarioId, ct);
        return usuario is null ? Problem(statusCode: 404, title: "Usuario no encontrado en la empresa.") : Ok(usuario);
    }, ct);
    [HttpPatch("{usuarioId:int}/roles/{rolId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> ActivarRol(int empresaId, int usuarioId, int rolId, [FromBody] ActivarUsuarioRolDto dto, CancellationToken ct) =>
        EjecutarAsync(async () => await service.ActivarRolAsync(empresaId, usuarioId, rolId, dto.Activo!.Value, ct)
            ? NoContent() : Problem(statusCode: 404, title: "Asignación no encontrada en la empresa."), ct);
}

