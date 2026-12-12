using System.Net.Http.Headers;
using AplicacionBlazor.DTOs.Auth;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class AuthApiService(HttpClient http, SesionWeb sesion) : IAuthApiService
{
    public async Task IniciarSesionAsync(LoginDto dto, CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/auth/login") { Content = JsonContent.Create(dto) };
        var login = await RespuestaApi.EnviarAsync<LoginRespuestaDto>(http, solicitud, null, ct);
        using var consulta = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        consulta.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        var acceso = await RespuestaApi.EnviarAsync<MiAccesoDto>(http, consulta, null, ct);
        try { sesion.Iniciar(login, acceso); }
        catch (InvalidOperationException) { throw new ApiException("La respuesta de acceso no es válida. Ingresá nuevamente."); }
    }

    public async Task CambiarContrasenaAsync(CambiarContrasenaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/auth/cambiar-contrasena") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested();
        if (sesion.Revision != revision) throw new ApiException("La respuesta pertenece a una sesión anterior.");
    }

    public async Task RefrescarAccesoAsync(CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        try
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
            var acceso = await RespuestaApi.EnviarAsync<MiAccesoDto>(http, solicitud, sesion, ct);
            ct.ThrowIfCancellationRequested();
            if (sesion.Revision != revision) throw new ApiException("La consulta pertenece a una sesión anterior.");
            sesion.ActualizarAcceso(acceso);
        }
        catch (Exception e) when (e is ApiException or OperationCanceledException or InvalidOperationException)
        {
            if (sesion.Revision == revision)
                sesion.Cerrar("No se pudieron confirmar tus accesos actualizados. Ingresá nuevamente para consultar el estado actual; no se repetirá el cambio.");
            if (e is InvalidOperationException) throw new ApiException("No se pudo confirmar la identidad actualizada.");
            throw;
        }
    }
}
