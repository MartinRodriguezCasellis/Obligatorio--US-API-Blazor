using System.Net;
using AplicacionBlazor.DTOs.Potrero;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class PotrerosApiService(HttpClient http, SesionWeb sesion,
    IEstablecimientosApiService establecimientos) : IPotrerosApiService
{
    public async Task<IReadOnlyList<PotreroDto>> ListarAsync(int empresaId, int establecimientoId, CancellationToken ct = default)
    {
        await ExigirEstablecimientoAsync(empresaId, establecimientoId, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/potreros?establecimientoId={establecimientoId}");
        var lista = await RespuestaApi.EnviarAsync<List<PotreroDto>>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (lista.Any(p => p.Id <= 0 || p.EstablecimientoId != establecimientoId)) throw NoDisponible();
        return lista;
    }

    public async Task<PotreroDto> ObtenerAsync(int empresaId, int establecimientoId, int id, CancellationToken ct = default)
    {
        if (id <= 0) throw NoDisponible();
        await ExigirEstablecimientoAsync(empresaId, establecimientoId, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/potreros/{id}");
        var dato = await RespuestaApi.EnviarAsync<PotreroDto>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (dato.Id != id || dato.EstablecimientoId != establecimientoId) throw NoDisponible();
        return dato;
    }

    public async Task DarDeBajaAsync(int empresaId, int establecimientoId, int id, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, gestion: true);
        await ObtenerAsync(empresaId, establecimientoId, id, ct);
        ExigirContexto(empresaId, gestion: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/potreros/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }

    private async Task ExigirEstablecimientoAsync(int empresaId, int establecimientoId, CancellationToken ct)
    {
        ExigirContexto(empresaId);
        if (establecimientoId <= 0) throw NoDisponible();
        var padre = await establecimientos.ObtenerAsync(empresaId, establecimientoId, ct);
        ExigirContexto(empresaId);
        if (padre.Id != establecimientoId || padre.EmpresaId != empresaId) throw NoDisponible();
    }

    public async Task<PotreroDto> CrearAsync(int empresaId, CrearPotreroDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, gestion: true);
        await ExigirEstablecimientoAsync(empresaId, dto.EstablecimientoId, ct);
        ExigirContexto(empresaId, gestion: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/potreros") { Content = JsonContent.Create(dto) };
        var creado = await RespuestaApi.EnviarAsync<PotreroDto>(http, solicitud, sesion, ct, escritura: true);
        ExigirContexto(empresaId);
        if (creado.Id <= 0 || creado.EstablecimientoId != dto.EstablecimientoId)
            throw new ApiException("No se pudo confirmar el alta en este contexto. Consultá el listado antes de volver a guardar.", resultadoIncierto: true);
        return creado;
    }

    public async Task ActualizarAsync(int empresaId, int establecimientoId, int id, ActualizarPotreroDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, gestion: true);
        await ObtenerAsync(empresaId, establecimientoId, id, ct);
        ExigirContexto(empresaId, gestion: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/potreros/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }

    private void ExigirContexto(int empresaId, bool gestion = false)
    {
        if (!sesion.Autenticada)
            throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId) throw NoDisponible();
        if (gestion && !sesion.PuedeGestionarPotreros)
            throw new ApiException("No tenés permiso para gestionar este potrero.", HttpStatusCode.Forbidden);
    }

    private static ApiException NoDisponible() => new("El potrero o establecimiento no está disponible en el contexto seleccionado.", HttpStatusCode.NotFound);
}
