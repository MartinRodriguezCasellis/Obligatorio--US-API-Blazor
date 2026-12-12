using AplicacionBlazor.DTOs.TipoEvento;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class TiposEventoApiService(HttpClient http, SesionWeb sesion) : ITiposEventoApiService
{
    public async Task<IReadOnlyList<TipoEventoDto>> ListarAsync(CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/tipos-evento");
        return await RespuestaApi.EnviarAsync<List<TipoEventoDto>>(http, solicitud, sesion, ct);
    }
    public async Task<TipoEventoDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ApiException("El tipo de evento no está disponible.", System.Net.HttpStatusCode.NotFound);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tipos-evento/{id}");
        var dato = await RespuestaApi.EnviarAsync<TipoEventoDto>(http, solicitud, sesion, ct);
        if (dato.Id != id) throw new ApiException("El tipo de evento no está disponible.", System.Net.HttpStatusCode.NotFound);
        return dato;
    }

    public async Task<TipoEventoDto> CrearAsync(CrearTipoEventoDto dto, CancellationToken ct = default)
    {
        ExigirGestion();
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/tipos-evento") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<TipoEventoDto>(http, solicitud, sesion, ct, escritura: true);
        if (dato.Id <= 0) throw new ApiException("No se pudo confirmar el alta. Consultá el listado antes de guardar otra vez.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int id, ActualizarTipoEventoDto dto, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/tipos-evento/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task DarDeBajaAsync(int id, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/tipos-evento/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task CorregirCategoriaAsync(int id, CorregirCategoriaTipoEventoDto dto, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Patch, $"api/tipos-evento/{id}/categoria") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    private void ExigirGestion(int? id = null)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        if (!sesion.PuedeGestionarCatalogos) throw new ApiException("Solo AdministradorGeneral puede administrar catálogos comunes.", System.Net.HttpStatusCode.Forbidden);
        if (id is <= 0) throw new ApiException("El registro no está disponible.", System.Net.HttpStatusCode.NotFound);
    }
}
