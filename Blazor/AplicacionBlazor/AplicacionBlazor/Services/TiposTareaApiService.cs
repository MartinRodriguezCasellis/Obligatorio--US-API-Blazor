using AplicacionBlazor.DTOs.TipoTarea;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class TiposTareaApiService(HttpClient http, SesionWeb sesion) : ITiposTareaApiService
{
    public async Task<IReadOnlyList<TipoTareaDto>> ListarAsync(CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/tipos-tarea");
        return await RespuestaApi.EnviarAsync<List<TipoTareaDto>>(http, solicitud, sesion, ct);
    }
    public async Task<TipoTareaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ApiException("El tipo de tarea no está disponible.", System.Net.HttpStatusCode.NotFound);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tipos-tarea/{id}");
        var dato = await RespuestaApi.EnviarAsync<TipoTareaDto>(http, solicitud, sesion, ct);
        if (dato.Id != id) throw new ApiException("El tipo de tarea no está disponible.", System.Net.HttpStatusCode.NotFound);
        return dato;
    }

    public async Task<TipoTareaDto> CrearAsync(CrearTipoTareaDto dto, CancellationToken ct = default)
    {
        ExigirGestion();
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/tipos-tarea") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<TipoTareaDto>(http, solicitud, sesion, ct, escritura: true);
        if (dato.Id <= 0) throw new ApiException("No se pudo confirmar el alta. Consultá el listado antes de guardar otra vez.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int id, ActualizarTipoTareaDto dto, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/tipos-tarea/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task DarDeBajaAsync(int id, CancellationToken ct = default)
    {
        ExigirGestion(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/tipos-tarea/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    private void ExigirGestion(int? id = null)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        if (!sesion.PuedeGestionarCatalogos) throw new ApiException("Solo AdministradorGeneral puede administrar catálogos comunes.", System.Net.HttpStatusCode.Forbidden);
        if (id is <= 0) throw new ApiException("El registro no está disponible.", System.Net.HttpStatusCode.NotFound);
    }
}
