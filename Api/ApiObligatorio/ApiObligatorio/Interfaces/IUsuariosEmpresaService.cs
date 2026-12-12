using ApiObligatorio.DTOs.Usuarios;
namespace ApiObligatorio.Interfaces;
public interface IUsuariosEmpresaService
{
    Task<IncorporacionUsuarioDto> IncorporarAsync(int empresaId, IncorporarUsuarioDto dto, CancellationToken ct);
    Task<IReadOnlyList<UsuarioEmpresaDto>> ListarAsync(int empresaId, CancellationToken ct);
    Task<IReadOnlyList<RolAsignableDto>> ListarRolesAsignablesAsync(int empresaId, CancellationToken ct);
    Task<UsuarioEmpresaDto?> ObtenerAsync(int empresaId, int usuarioId, CancellationToken ct);
    Task<bool> ActivarRolAsync(int empresaId, int usuarioId, int rolId, bool activo, CancellationToken ct);
}

