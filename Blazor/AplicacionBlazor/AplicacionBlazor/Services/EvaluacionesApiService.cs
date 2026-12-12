using System.Net;
using AplicacionBlazor.DTOs.Evaluacion;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class EvaluacionesApiService(HttpClient http, SesionWeb sesion, ITareasApiService tareas) : IEvaluacionesApiService
{
    private static ApiException NoDisponible() => new("La evaluación no está disponible en el contexto de esta tarea.", HttpStatusCode.NotFound);
    private void Exigir(int empresa, long revision, CancellationToken ct, bool escribir = false)
    {
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresa, revision);
        if (escribir && !sesion.PuedeCorregirTareas)
            throw new ApiException("No tenés permiso para gestionar evaluaciones.", HttpStatusCode.Forbidden);
    }
    private async Task ContextoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, long revision, CancellationToken ct)
    {
        Exigir(empresa, revision, ct);
        var dato = await tareas.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, ct);
        Exigir(empresa, revision, ct);
        if (dato.Id != tarea || dato.CampaniaId != campania) throw NoDisponible();
    }
    private static EvaluacionDto Comprobar(EvaluacionDto dato, int tarea, int? id = null)
    {
        if (dato.Id <= 0 || dato.TareaId != tarea || id.HasValue && dato.Id != id) throw NoDisponible();
        return dato;
    }
    public async Task<IReadOnlyList<EvaluacionDto>> ListarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/evaluaciones?empresaId={empresa}&tareaId={tarea}");
        var lista = await RespuestaApi.EnviarAsync<List<EvaluacionDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(e => e is null || e.TareaId != tarea || e.Id <= 0 || !e.Activo) || lista.Select(e => e.Id).Distinct().Count() != lista.Count) throw NoDisponible();
        return lista;
    }
    public async Task<EvaluacionDto> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        if (id <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/evaluaciones/{id}");
        var dato = await RespuestaApi.EnviarAsync<EvaluacionDto>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        return Comprobar(dato, tarea, id);
    }
    public async Task<EvaluacionDto> CrearAsync(int empresa, int establecimiento, int potrero, int campania, CrearEvaluacionDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        Exigir(empresa, revision, ct, true);
        await ContextoAsync(empresa, establecimiento, potrero, campania, dto.TareaId, revision, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/evaluaciones") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<EvaluacionDto>(http, solicitud, sesion, ct, escritura: true);
        Exigir(empresa, revision, ct);
        if (dato.Id <= 0 || dato.TareaId != dto.TareaId)
            throw new ApiException("No se pudo confirmar la evaluación en este contexto. Consultá el estado actual antes de volver a guardar.", resultadoIncierto: true);
        return dato;
    }
    public Task ActualizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, ActualizarEvaluacionDto dto, CancellationToken ct = default) =>
        CambiarAsync(empresa, establecimiento, potrero, campania, tarea, id, HttpMethod.Put, dto, ct);
    public Task DarDeBajaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, CancellationToken ct = default) =>
        CambiarAsync(empresa, establecimiento, potrero, campania, tarea, id, HttpMethod.Delete, null, ct);
    private async Task CambiarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int id, HttpMethod metodo, ActualizarEvaluacionDto? dto, CancellationToken ct)
    {
        var revision = sesion.Revision;
        Exigir(empresa, revision, ct, true);
        await ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, id, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(metodo, $"api/evaluaciones/{id}");
        if (dto is not null) solicitud.Content = JsonContent.Create(dto);
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
    }
}
