using System.Net;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class TareasApiService(HttpClient http, SesionWeb sesion, ICampaniasApiService campanias,
    IContratistasApiService contratistas) : ITareasApiService
{
    private void Exigir(int empresa, long revision, CancellationToken ct, bool crear = false, bool corregir = false)
    {
        ct.ThrowIfCancellationRequested();
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (sesion.Revision != revision || empresa <= 0 || sesion.EmpresaActual?.EmpresaId != empresa) throw NoDisponible();
        if (crear && !sesion.PuedeRegistrarTareas || corregir && !sesion.PuedeCorregirTareas)
            throw new ApiException("No tenés permiso para esta operación de tareas.", HttpStatusCode.Forbidden);
    }
    private static ApiException NoDisponible() => new("La tarea o sus referencias no están disponibles en el contexto seleccionado.", HttpStatusCode.NotFound);
    private async Task ReferenciasAsync(int empresa, int establecimiento, int potrero, int campania, int? evento, int? contratista, CancellationToken ct)
    {
        if (evento is { } ev)
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/eventos/{ev}");
            var dato = await RespuestaApi.EnviarAsync<EventoDto>(http, solicitud, sesion, ct);
            if (dato.Id != ev || dato.CampaniaId != campania) throw NoDisponible();
        }
        if (contratista is { } co) await contratistas.ObtenerAsync(empresa, co, ct);
    }
    public async Task<IReadOnlyList<TareaDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int? evento = null, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct);
        await campanias.ObtenerAsync(empresa, establecimiento, potrero, campania, ct);
        await ReferenciasAsync(empresa, establecimiento, potrero, campania, evento, null, ct);
        Exigir(empresa, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas?empresaId={empresa}&campaniaId={campania}" + (evento.HasValue ? $"&eventoOrigenId={evento}" : ""));
        var lista = await RespuestaApi.EnviarAsync<List<TareaDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(t => t is null || t.Id <= 0 || t.CampaniaId != campania || !t.Activo || t.UbicacionEfectiva is null || t.Avance is null || evento.HasValue && t.EventoOrigenId != evento) || lista.Select(t => t.Id).Distinct().Count() != lista.Count) throw NoDisponible();
        foreach (var id in lista.Where(t => t.EventoOrigenId.HasValue).Select(t => t.EventoOrigenId!.Value).Distinct())
            await ReferenciasAsync(empresa, establecimiento, potrero, campania, id, null, ct);
        foreach (var id in lista.Where(t => t.ContratistaId.HasValue).Select(t => t.ContratistaId!.Value).Distinct())
            await ReferenciasAsync(empresa, establecimiento, potrero, campania, null, id, ct);
        Exigir(empresa, revision, ct); return lista;
    }
    public async Task<TareaDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct);
        if (id <= 0) throw NoDisponible();
        await campanias.ObtenerAsync(empresa, establecimiento, potrero, campania, ct); Exigir(empresa, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{id}");
        var dato = await RespuestaApi.EnviarAsync<TareaDto>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (dato.Id != id || dato.CampaniaId != campania || dato.UbicacionEfectiva is null || dato.Avance is null) throw NoDisponible();
        await ReferenciasAsync(empresa, establecimiento, potrero, campania, dato.EventoOrigenId, dato.ContratistaId, ct);
        Exigir(empresa, revision, ct); return dato;
    }
    public async Task<TareaDto> CrearAsync(int empresa, int establecimiento, int potrero, CrearTareaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, crear: true);
        await campanias.ObtenerAsync(empresa, establecimiento, potrero, dto.CampaniaId, ct);
        await ReferenciasAsync(empresa, establecimiento, potrero, dto.CampaniaId, dto.EventoOrigenId, dto.ContratistaId, ct);
        Exigir(empresa, revision, ct, crear: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/tareas") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<TareaDto>(http, solicitud, sesion, ct, escritura: true);
        Exigir(empresa, revision, ct);
        if (dato.Id <= 0 || dato.CampaniaId != dto.CampaniaId || dato.EventoOrigenId != dto.EventoOrigenId || dato.ContratistaId != dto.ContratistaId)
            throw new ApiException("No se pudo confirmar la tarea en este contexto. Consultá el listado.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int id, ActualizarTareaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, corregir: true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, id, ct);
        await ReferenciasAsync(empresa, establecimiento, potrero, campania, dto.EventoOrigenId, dto.ContratistaId, ct);
        Exigir(empresa, revision, ct, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/tareas/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }
    public async Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, corregir: true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, id, ct); Exigir(empresa, revision, ct, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/tareas/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }

    public Task EstablecerCostoAsync(int empresa, int establecimiento, int potrero, int campania, int id, ActualizarCostoTareaDto dto, CancellationToken ct = default) =>
        EscribirCierreAsync(empresa, establecimiento, potrero, campania, id, HttpMethod.Put, "costo", JsonContent.Create(dto), ct);

    public Task FinalizarAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancellationToken ct = default) =>
        EscribirCierreAsync(empresa, establecimiento, potrero, campania, id, HttpMethod.Post, "finalizar", null, ct);

    public Task CancelarAsync(int empresa, int establecimiento, int potrero, int campania, int id, CancelarTareaDto dto, CancellationToken ct = default) =>
        EscribirCierreAsync(empresa, establecimiento, potrero, campania, id, HttpMethod.Post, "cancelar", JsonContent.Create(dto), ct);

    private async Task EscribirCierreAsync(int empresa, int establecimiento, int potrero, int campania, int id,
        HttpMethod metodo, string accion, HttpContent? contenido, CancellationToken ct)
    {
        using var solicitud = new HttpRequestMessage(metodo, $"api/tareas/{id}/{accion}") { Content = contenido };
        var revision = sesion.Revision;
        Exigir(empresa, revision, ct, corregir: true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, id, ct);
        Exigir(empresa, revision, ct, corregir: true);
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
    }
}
