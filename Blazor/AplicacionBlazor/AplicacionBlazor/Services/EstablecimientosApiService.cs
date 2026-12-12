using AplicacionBlazor.DTOs.Establecimiento;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class EstablecimientosApiService(HttpClient http, SesionWeb sesion) : IEstablecimientosApiService
{
    public async Task<IReadOnlyList<EstablecimientoDto>> ListarAsync(int empresaId, CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/establecimientos?empresaId={empresaId}");
        return await RespuestaApi.EnviarAsync<List<EstablecimientoDto>>(http, solicitud, sesion, ct);
    }

    public async Task<EstablecimientoDto> CrearAsync(CrearEstablecimientoDto dto, CancellationToken ct = default)
    {
        if (!sesion.PuedeCrearEstablecimientos || dto.EmpresaId != sesion.EmpresaActual?.EmpresaId)
            throw new ApiException("No tenés permiso para crear un establecimiento en este contexto.", System.Net.HttpStatusCode.Forbidden);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/establecimientos") { Content = JsonContent.Create(dto) };
        return await RespuestaApi.EnviarAsync<EstablecimientoDto>(http, solicitud, sesion, ct, escritura: true);
    }

    public async Task<EstablecimientoDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default)
    {
        ExigirContexto(empresaId);
        if (id <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/establecimientos/{id}");
        var establecimiento = await RespuestaApi.EnviarAsync<EstablecimientoDto>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (establecimiento.EmpresaId != empresaId || establecimiento.Id != id) throw NoDisponible();
        return establecimiento;
    }

    public async Task ActualizarAsync(int empresaId, int id, ActualizarEstablecimientoDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, gestion: true);
        await ObtenerAsync(empresaId, id, ct);
        ExigirContexto(empresaId, gestion: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/establecimientos/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }

    public async Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, gestion: true);
        await ObtenerAsync(empresaId, id, ct);
        ExigirContexto(empresaId, gestion: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/establecimientos/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }

    private void ExigirContexto(int empresaId, bool gestion = false)
    {
        if (!sesion.Autenticada)
            throw new ApiException("Ingresá nuevamente para continuar.", System.Net.HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId) throw NoDisponible();
        if (gestion && !sesion.PuedeGestionarEstablecimientos)
            throw new ApiException("No tenés permiso para gestionar este establecimiento.", System.Net.HttpStatusCode.Forbidden);
    }

    private static ApiException NoDisponible() => new("El establecimiento no está disponible en la empresa seleccionada.", System.Net.HttpStatusCode.NotFound);
}
