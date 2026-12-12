using System.Net;
using AplicacionBlazor.DTOs.Fotografia;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
namespace AplicacionBlazor.Services;

public sealed class FotografiasApiService(HttpClient http, SesionWeb sesion,
    IEventosApiService eventos, IEjecucionesApiService jornadas) : IFotografiasApiService
{
    public async Task<IReadOnlyList<FotografiaDto>> ListarAsync(int empresa, int establecimiento, int potrero,
        int campania, int? evento, int? tarea, int? jornada, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        void Exigir() { ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresa, revision); }
        ApiException NoDisponible() => new("Las fotografías no están disponibles en este contexto.", HttpStatusCode.NotFound);
        Exigir();
        if (evento is > 0 && tarea is null && jornada is null)
            await eventos.ObtenerAsync(empresa, establecimiento, potrero, campania, evento.Value, ct);
        else if (evento is null && tarea is > 0 && jornada is > 0)
            await jornadas.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea.Value, jornada.Value, ct);
        else throw NoDisponible();
        Exigir();
        var filtro = evento.HasValue ? $"eventoId={evento}" : $"ejecucionTareaId={jornada}";
        using var solicitud = new HttpRequestMessage(HttpMethod.Get,
            $"api/fotografias?empresaId={empresa}&{filtro}&incluirInactivas=true");
        var datos = await RespuestaApi.EnviarAsync<List<FotografiaDto>>(http, solicitud, sesion, ct);
        Exigir();
        if (datos.Any(f => f is null || f.Id <= 0 || f.EventoId != evento || f.EjecucionTareaId != jornada ||
            !Uri.TryCreate(f.UrlArchivo, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps) ||
            datos.Select(f => f.Id).Distinct().Count() != datos.Count) throw NoDisponible();
        return datos;
    }
}
