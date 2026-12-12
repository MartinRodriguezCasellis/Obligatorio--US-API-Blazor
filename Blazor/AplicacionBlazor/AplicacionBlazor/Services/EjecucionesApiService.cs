using System.Net;
using AplicacionBlazor.DTOs.Ejecucion;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class EjecucionesApiService(HttpClient http, SesionWeb sesion, ITareasApiService tareas) : IEjecucionesApiService
{
    private static ApiException NoDisponible() => new("La jornada o su tarea no están disponibles en el contexto seleccionado.", HttpStatusCode.NotFound);
    private void Exigir(int empresa, long revision, CancellationToken ct, bool crear = false, bool corregir = false)
    {
        ct.ThrowIfCancellationRequested();
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (sesion.Revision != revision || empresa <= 0 || sesion.EmpresaActual?.EmpresaId != empresa) throw NoDisponible();
        if (crear && !sesion.PuedeRegistrarJornadas || corregir && !sesion.PuedeCorregirJornadas)
            throw new ApiException("No tenés permiso para esta operación de jornadas.", HttpStatusCode.Forbidden);
    }
    private async Task<TareaDto> ContextoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, long revision, CancellationToken ct)
    {
        Exigir(empresa, revision, ct);
        if (tarea <= 0) throw NoDisponible();
        var dato = await tareas.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, ct);
        Exigir(empresa, revision, ct);
        if (dato.Id != tarea || dato.CampaniaId != campania) throw NoDisponible();
        return dato;
    }
    private static bool Coincide(EjecucionDto? e, TareaDto tarea) => e is not null && e.Id > 0 && e.RegistradaPorId > 0 && (e.RealizadaPorId is null or > 0) && e.TareaId == tarea.Id && e.ContratistaId == tarea.ContratistaId;
    public async Task<IReadOnlyList<EjecucionDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision; var padre = await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/ejecuciones?empresaId={empresa}&tareaId={tarea}");
        var lista = await RespuestaApi.EnviarAsync<List<EjecucionDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(e => !Coincide(e, padre) || !e.Activo) || lista.Select(e => e.Id).Distinct().Count() != lista.Count) throw NoDisponible();
        return lista;
    }
    public async Task<EjecucionDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; var padre = await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        if (id <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/ejecuciones/{id}");
        var dato = await RespuestaApi.EnviarAsync<EjecucionDto>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (!Coincide(dato, padre) || dato.Id != id) throw NoDisponible();
        return dato;
    }
    public async Task<IReadOnlyList<EjecutorDisponibleDto>> ListarEjecutoresAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision; await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/ejecutores-disponibles");
        var lista = await RespuestaApi.EnviarAsync<List<EjecutorDisponibleDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(u => u is null || u.UsuarioId <= 0 || u.NombreCompleto is null) || lista.Select(u => u.UsuarioId).Distinct().Count() != lista.Count) throw NoDisponible();
        return lista;
    }
    public async Task<EjecucionDto> CrearAsync(int empresa, int establecimiento, int potrero, int campania, CrearEjecucionDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, crear: true);
        var padre = await ContextoAsync(empresa, establecimiento, potrero, campania, dto.TareaId, revision, ct);
        Exigir(empresa, revision, ct, crear: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/ejecuciones") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<EjecucionDto>(http, solicitud, sesion, ct, escritura: true);
        Exigir(empresa, revision, ct);
        if (!Coincide(dato, padre) || !dato.Activo || dato.RealizadaPorId != dto.RealizadaPorId || dato.RegistradaPorId != sesion.Acceso!.Usuario.Id)
            throw new ApiException("No se pudo confirmar la jornada en este contexto. Consultá el estado actual antes de otra escritura.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, ActualizarEjecucionDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, corregir: true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, id, ct); Exigir(empresa, revision, ct, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/ejecuciones/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }
    public async Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, corregir: true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, id, ct); Exigir(empresa, revision, ct, corregir: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/ejecuciones/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }
}
