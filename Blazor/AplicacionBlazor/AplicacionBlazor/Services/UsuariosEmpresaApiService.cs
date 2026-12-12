using System.Net;
using AplicacionBlazor.DTOs.UsuariosEmpresa;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class UsuariosEmpresaApiService(HttpClient http, SesionWeb sesion) : IUsuariosEmpresaApiService
{
    public async Task<IReadOnlyList<UsuarioEmpresaDto>> ListarAsync(int empresaId, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, Ruta(empresaId));
        var datos = await RespuestaApi.EnviarAsync<List<UsuarioEmpresaDto>>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
        if (datos.Any(d => !Valido(d)) || datos.Select(d => d.UsuarioId).Distinct().Count() != datos.Count)
            throw NoDisponible();
        return datos;
    }

    public async Task<UsuarioEmpresaDto> ObtenerAsync(int empresaId, int usuarioId, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        if (usuarioId <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"{Ruta(empresaId)}/{usuarioId}");
        var dato = await RespuestaApi.EnviarAsync<UsuarioEmpresaDto>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
        if (dato.UsuarioId != usuarioId || !Valido(dato)) throw NoDisponible();
        return dato;
    }

    public async Task<IReadOnlyList<RolAsignableDto>> ListarRolesAsignablesAsync(int empresaId, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"{Ruta(empresaId)}/roles-asignables");
        var datos = await RespuestaApi.EnviarAsync<List<RolAsignableDto>>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
        if (datos.Any(r => r is null || r.RolId <= 0 || r.Nombre is not ("AdministradorEmpresa" or "IngenieroAgronomo" or "Operario")) ||
            datos.Select(r => r.RolId).Distinct().Count() != datos.Count)
            throw new ApiException("La API no devolvió opciones de roles válidas. Volvé a consultar.");
        return datos;
    }

    public async Task<IncorporacionUsuarioDto> IncorporarAsync(int empresaId, IncorporarUsuarioDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, Ruta(empresaId)) { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<IncorporacionUsuarioDto>(http, solicitud, sesion, ct, escritura: true);
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
        if (dato.UsuarioId <= 0 || dato.EmpresaId != empresaId || dato.RolId != dto.RolId ||
            dato.Resultado is not ("Creada" or "Reactivada" or "YaActiva") || (dato.UsuarioCreado && dato.Resultado != "Creada"))
            throw new ApiException("No se pudo confirmar la incorporación. Consultá los miembros de esta empresa antes de volver a intentar.", resultadoIncierto: true);
        return dato;
    }

    public async Task CambiarAsignacionAsync(int empresaId, int usuarioId, int rolId, ActivarUsuarioRolDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        if (rolId <= 0 || dto.Activo is null) throw new ApiException("Seleccioná una asignación y su actividad.", HttpStatusCode.BadRequest);
        var miembro = await ObtenerAsync(empresaId, usuarioId, ct);
        ExigirContexto(empresaId, revision);
        if (!miembro.Roles.Any(r => r.RolId == rolId)) throw NoDisponible();
        var propia = sesion.Acceso?.Usuario.Id == usuarioId;
        using var solicitud = new HttpRequestMessage(HttpMethod.Patch, $"{Ruta(empresaId)}/{usuarioId}/roles/{rolId}") { Content = JsonContent.Create(dto) };
        try { await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); }
        catch (ApiException e) when (propia && e.ResultadoIncierto)
        {
            if (sesion.Revision == revision) sesion.Cerrar("No se pudo confirmar el cambio de tu asignación. Ingresá nuevamente y consultá tus accesos; no se repetirá la escritura.");
            throw;
        }
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
    }

    public async Task RestablecerContrasenaAsync(int empresaId, int usuarioId, RestablecerContrasenaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ExigirContexto(empresaId, revision);
        if (sesion.Acceso is not { AdministradorGeneral: true }) throw new ApiException("Solo AdministradorGeneral puede restablecer contraseñas.", HttpStatusCode.Forbidden);
        await ObtenerAsync(empresaId, usuarioId, ct);
        ExigirContexto(empresaId, revision);
        using var solicitud = new HttpRequestMessage(HttpMethod.Patch, $"api/usuarios/{usuarioId}/contrasena") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ExigirContexto(empresaId, revision);
    }

    private void ExigirContexto(int empresaId, long revision)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId || sesion.Revision != revision) throw NoDisponible();
        if (!sesion.PuedeAdministrarUsuariosEmpresa)
            throw new ApiException("Solo AG/AE autorizados pueden administrar usuarios de esta empresa.", HttpStatusCode.Forbidden);
    }
    private static string Ruta(int empresaId) => $"api/empresas/{empresaId}/usuarios";
    private static bool Valido(UsuarioEmpresaDto? dato) => dato is not null && dato.UsuarioId > 0 && dato.Roles is not null && dato.Roles.All(r => r is not null && r.RolId > 0);
    private static ApiException NoDisponible() => new("El usuario o la consulta no están disponibles en la empresa seleccionada.", HttpStatusCode.NotFound);
}
