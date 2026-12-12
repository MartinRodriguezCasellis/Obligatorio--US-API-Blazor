using ApiObligatorio.DTOs.Auth;
using ApiObligatorio.DTOs.Usuarios;
namespace ApiObligatorio.Interfaces;
public interface IAuthService
{
    Task<LoginRespuestaDto?> LoginAsync(LoginDto dto, CancellationToken ct);
    Task<MiAccesoDto> MeAsync(CancellationToken ct);
    Task<bool> CambiarContrasenaAsync(CambiarContrasenaDto dto, CancellationToken ct);
    Task<bool> RestablecerContrasenaAsync(int usuarioId, RestablecerContrasenaDto dto, CancellationToken ct);
}

