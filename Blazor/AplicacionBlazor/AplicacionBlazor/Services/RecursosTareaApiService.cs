using System.Net;
using AplicacionBlazor.DTOs.RecursosTarea;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class RecursosTareaApiService(HttpClient http, SesionWeb sesion, ITareasApiService tareas,
    IInsumosApiService insumos, IMaquinariasApiService maquinarias) : IRecursosTareaApiService
{
    private static ApiException NoDisponible() => new("El recurso utilizado no está disponible en el contexto de esta tarea.", HttpStatusCode.NotFound);
    private void Exigir(int empresa, long revision, CancellationToken ct, bool escribir = false)
    {
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresa, revision);
        if (escribir && !sesion.PuedeCorregirTareas)
            throw new ApiException("No tenés permiso para corregir los recursos de esta tarea.", HttpStatusCode.Forbidden);
    }
    private async Task ContextoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, long revision, CancellationToken ct)
    {
        Exigir(empresa, revision, ct);
        var dato = await tareas.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, ct);
        Exigir(empresa, revision, ct);
        if (dato.Id != tarea || dato.CampaniaId != campania) throw NoDisponible();
    }
    public async Task<IReadOnlyList<TareaInsumoDto>> ListarInsumosAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/insumos");
        var lista = await RespuestaApi.EnviarAsync<List<TareaInsumoDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(d => d is null || d.TareaId != tarea || d.InsumoId <= 0 || !d.Activo) || lista.Select(d => d.InsumoId).Distinct().Count() != lista.Count) throw NoDisponible();
        return lista;
    }
    public async Task<IReadOnlyList<TareaMaquinariaDto>> ListarMaquinariasAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/maquinarias");
        var lista = await RespuestaApi.EnviarAsync<List<TareaMaquinariaDto>>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (lista.Any(d => d is null || d.TareaId != tarea || d.MaquinariaId <= 0 || !d.Activo) || lista.Select(d => d.MaquinariaId).Distinct().Count() != lista.Count) throw NoDisponible();
        return lista;
    }
    public async Task<TareaInsumoDto> ObtenerInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        if (insumo <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/insumos/{insumo}");
        var dato = await RespuestaApi.EnviarAsync<TareaInsumoDto>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (dato.TareaId != tarea || dato.InsumoId != insumo) throw NoDisponible();
        return dato;
    }
    public async Task<TareaMaquinariaDto> ObtenerMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        if (maquinaria <= 0) throw NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/maquinarias/{maquinaria}");
        var dato = await RespuestaApi.EnviarAsync<TareaMaquinariaDto>(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
        if (dato.TareaId != tarea || dato.MaquinariaId != maquinaria) throw NoDisponible();
        return dato;
    }
    public async Task EstablecerInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, ActualizarTareaInsumoDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, true);
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        await insumos.ObtenerAsync(empresa, insumo, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/tareas/{tarea}/insumos/{insumo}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
    }
    public async Task EstablecerMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, true);
        await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        await maquinarias.ObtenerAsync(empresa, maquinaria, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/tareas/{tarea}/maquinarias/{maquinaria}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
    }
    public async Task InactivarInsumoAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int insumo, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, true);
        await ObtenerInsumoAsync(empresa, establecimiento, potrero, campania, tarea, insumo, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/tareas/{tarea}/insumos/{insumo}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }
    public async Task InactivarMaquinariaAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, int maquinaria, CancellationToken ct = default)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, true);
        await ObtenerMaquinariaAsync(empresa, establecimiento, potrero, campania, tarea, maquinaria, ct);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/tareas/{tarea}/maquinarias/{maquinaria}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct); Exigir(empresa, revision, ct);
    }
}
