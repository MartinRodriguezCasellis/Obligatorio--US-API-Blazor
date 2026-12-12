using AplicacionBlazor.DTOs.Auth;
namespace AplicacionBlazor.Interfaces;

public interface IAuthApiService
{
    Task IniciarSesionAsync(LoginDto dto, CancellationToken ct = default);
    Task CambiarContrasenaAsync(CambiarContrasenaDto dto, CancellationToken ct = default);
    Task RefrescarAccesoAsync(CancellationToken ct = default);
}
