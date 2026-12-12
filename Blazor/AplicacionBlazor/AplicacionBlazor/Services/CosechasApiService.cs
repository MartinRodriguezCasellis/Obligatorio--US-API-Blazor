using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Cosecha;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class CosechasApiService(HttpClient http, SesionWeb sesion, ITareasApiService tareas, ICampaniasApiService campanias) : ICosechasApiService
{
    private static ApiException NoDisponible() => new("La cosecha o el cultivo no están disponibles en el contexto seleccionado.", HttpStatusCode.NotFound);
    private void Exigir(int empresa, long revision, CancellationToken ct, bool escribir = false)
    {
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresa, revision);
        if (escribir && !sesion.PuedeGestionarCampanias) throw new ApiException("No tenés permiso para gestionar cosechas o pérdidas.", HttpStatusCode.Forbidden);
    }
    private async Task<CampaniaDto> ContextoAsync(int empresa, int establecimiento, int potrero, int campania, int? tarea, long revision, CancellationToken ct)
    {
        Exigir(empresa, revision, ct);
        var dato = await campanias.ObtenerAsync(empresa, establecimiento, potrero, campania, ct);
        if (tarea is { } id)
        {
            var trabajo = await tareas.ObtenerAsync(empresa, establecimiento, potrero, campania, id, ct);
            if (trabajo.Id != id || trabajo.CampaniaId != campania) throw NoDisponible();
        }
        Exigir(empresa, revision, ct); return dato;
    }
    private static void Cultivo(CampaniaDto campania, int id)
    { if (id <= 0 || !campania.Cultivos.Any(c => c.Id == id && c.CampaniaId == campania.Id)) throw NoDisponible(); }
    public async Task<CosechaDto?> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        var contexto = await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        CosechaDto dato;
        try
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/tareas/{tarea}/cosecha");
            dato = await RespuestaApi.EnviarAsync<CosechaDto>(http, solicitud, sesion, ct);
        }
        catch (ApiException e) when (e.Estado == HttpStatusCode.NotFound)
        {
            await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
            return null;
        }
        Exigir(empresa, revision, ct);
        if (dato.TareaId != tarea) throw NoDisponible();
        Cultivo(contexto, dato.CampaniaCultivoId); return dato;
    }
    public Task PrepararAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, PrepararCosechaDto dto, CancellationToken ct = default) =>
        EscribirAsync(empresa, establecimiento, potrero, campania, tarea, dto.CampaniaCultivoId, HttpMethod.Put, $"api/tareas/{tarea}/cosecha", dto, ct);
    public Task FinalizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, FinalizarCosechaDto dto, CancellationToken ct = default) =>
        EscribirAsync(empresa, establecimiento, potrero, campania, tarea, null, HttpMethod.Post, $"api/tareas/{tarea}/cosecha/finalizar", dto, ct);
    public Task PerderAsync(int empresa, int establecimiento, int potrero, int campania, int cultivo, PerderCultivoDto dto, CancellationToken ct = default) =>
        EscribirAsync(empresa, establecimiento, potrero, campania, null, cultivo, HttpMethod.Post, $"api/campanias/{campania}/cultivos/{cultivo}/perdida", dto, ct);
    private async Task EscribirAsync<T>(int empresa, int establecimiento, int potrero, int campania, int? tarea, int? cultivo, HttpMethod metodo, string ruta, T dto, CancellationToken ct)
    {
        var revision = sesion.Revision; Exigir(empresa, revision, ct, true);
        var contexto = await ContextoAsync(empresa, establecimiento, potrero, campania, tarea, revision, ct);
        if (cultivo is { } id) Cultivo(contexto, id);
        Exigir(empresa, revision, ct, true);
        using var solicitud = new HttpRequestMessage(metodo, ruta) { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresa, revision, ct);
    }
}
