using AplicacionBlazor.DTOs.Cultivo;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class CultivosApiService(HttpClient http, SesionWeb sesion) : ICultivosApiService
{
    public async Task<IReadOnlyList<CultivoDto>> ListarAsync(CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/cultivos");
        return await RespuestaApi.EnviarAsync<List<CultivoDto>>(http, solicitud, sesion, ct);
    }
    public async Task<CultivoDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ApiException("El cultivo no está disponible.", System.Net.HttpStatusCode.NotFound);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/cultivos/{id}");
        var dato = await RespuestaApi.EnviarAsync<CultivoDto>(http, solicitud, sesion, ct);
        if (dato.Id != id) throw new ApiException("El cultivo no está disponible.", System.Net.HttpStatusCode.NotFound);
        return dato;
    }

    public async Task<CultivoDto> CrearAsync(CrearCultivoDto dto, CancellationToken ct = default)
    {
        ExigirGestion();
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/cultivos") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<CultivoDto>(http, solicitud, sesion, ct, escritura: true);
        if (dato.Id <= 0) throw new ApiException("No se pudo confirmar el alta. Consultá el listado antes de guardar otra vez.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int id, ActualizarCultivoDto dto, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/cultivos/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task DarDeBajaAsync(int id, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/cultivos/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    private void ExigirGestion(int? id = null)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        if (!sesion.PuedeGestionarCatalogos) throw new ApiException("Solo AdministradorGeneral puede administrar catálogos comunes.", System.Net.HttpStatusCode.Forbidden);
        if (id is <= 0) throw new ApiException("El registro no está disponible.", System.Net.HttpStatusCode.NotFound);
    }
}
