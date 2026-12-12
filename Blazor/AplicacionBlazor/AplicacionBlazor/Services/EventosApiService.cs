using System.Net;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class EventosApiService(HttpClient http, SesionWeb sesion, ICampaniasApiService campanias) : IEventosApiService
{
    public async Task<IReadOnlyList<EventoDto>> ListarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, CancellationToken ct = default)
    {
        ExigirContexto(empresaId);
        await campanias.ObtenerAsync(empresaId, establecimientoId, potreroId, campaniaId, ct);
        ExigirContexto(empresaId);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/eventos?empresaId={empresaId}&campaniaId={campaniaId}");
        var lista = await RespuestaApi.EnviarAsync<List<EventoDto>>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (lista.Any(e => e.Id <= 0 || e.CampaniaId != campaniaId)) throw NoDisponible();
        return lista;
    }
    public async Task<EventoDto> ObtenerAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, CancellationToken ct = default)
    {
        if (id <= 0) throw NoDisponible();
        ExigirContexto(empresaId);
        await campanias.ObtenerAsync(empresaId, establecimientoId, potreroId, campaniaId, ct);
        ExigirContexto(empresaId);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/eventos/{id}");
        var dato = await RespuestaApi.EnviarAsync<EventoDto>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (dato.Id != id || dato.CampaniaId != campaniaId) throw NoDisponible();
        return dato;
    }
    public async Task<EventoDto> CrearAsync(int empresaId, int establecimientoId, int potreroId, CrearEventoDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId);
        if (!sesion.PuedeRegistrarEventos) throw new ApiException("No tenés permiso para registrar eventos.", HttpStatusCode.Forbidden);
        await campanias.ObtenerAsync(empresaId, establecimientoId, potreroId, dto.CampaniaId, ct);
        ExigirContexto(empresaId);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/eventos") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<EventoDto>(http, solicitud, sesion, ct, escritura: true);
        ExigirContexto(empresaId);
        if (dato.Id <= 0 || dato.CampaniaId != dto.CampaniaId) throw new ApiException("No se pudo confirmar el evento en este contexto. Consultá el listado antes de volver a guardar.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, ActualizarEventoDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, corregir: true);
        await ObtenerAsync(empresaId, establecimientoId, potreroId, campaniaId, id, ct);
        ExigirContexto(empresaId, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/eventos/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task DarDeBajaAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId, int id, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, corregir: true);
        await ObtenerAsync(empresaId, establecimientoId, potreroId, campaniaId, id, ct);
        ExigirContexto(empresaId, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/eventos/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    private void ExigirContexto(int empresaId, bool corregir = false)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId) throw NoDisponible();
        if (corregir && !sesion.PuedeCorregirEventos) throw new ApiException("No tenés permiso para corregir o inactivar eventos.", HttpStatusCode.Forbidden);
    }
    private static ApiException NoDisponible() => new("El evento o sus padres no están disponibles en el contexto seleccionado.", HttpStatusCode.NotFound);
}
