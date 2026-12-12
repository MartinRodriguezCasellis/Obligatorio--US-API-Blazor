using AplicacionBlazor.DTOs.UsuariosEmpresa;

namespace AplicacionBlazor.Interfaces;

public interface IUsuariosEmpresaApiService
{
    Task<IReadOnlyList<UsuarioEmpresaDto>> ListarAsync(int empresaId, CancellationToken ct = default);
    Task<UsuarioEmpresaDto> ObtenerAsync(int empresaId, int usuarioId, CancellationToken ct = default);
    Task<IReadOnlyList<RolAsignableDto>> ListarRolesAsignablesAsync(int empresaId, CancellationToken ct = default);
    Task<IncorporacionUsuarioDto> IncorporarAsync(int empresaId, IncorporarUsuarioDto dto, CancellationToken ct = default);
    Task CambiarAsignacionAsync(int empresaId, int usuarioId, int rolId, ActivarUsuarioRolDto dto, CancellationToken ct = default);
    Task RestablecerContrasenaAsync(int empresaId, int usuarioId, RestablecerContrasenaDto dto, CancellationToken ct = default);
}
