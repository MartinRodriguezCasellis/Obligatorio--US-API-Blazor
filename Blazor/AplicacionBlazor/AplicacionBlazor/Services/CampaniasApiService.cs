using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class CampaniasApiService(HttpClient http, SesionWeb sesion, IPotrerosApiService potreros) : ICampaniasApiService
{
    public async Task<IReadOnlyList<CampaniaDto>> ListarAsync(int empresaId, int establecimientoId, int potreroId, CancellationToken ct = default)
    {
        await ExigirPotreroAsync(empresaId, establecimientoId, potreroId, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/campanias?empresaId={empresaId}&potreroId={potreroId}");
        var lista = await RespuestaApi.EnviarAsync<List<CampaniaDto>>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (lista.Any(c => !Coincide(c, potreroId))) throw NoDisponible();
        return lista;
    }
    public async Task<CampaniaDto> ObtenerAsync(int empresaId, int establecimientoId, int potreroId, int id, CancellationToken ct = default)
    {
        if (id <= 0) throw NoDisponible();
        await ExigirPotreroAsync(empresaId, establecimientoId, potreroId, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/campanias/{id}");
        var dato = await RespuestaApi.EnviarAsync<CampaniaDto>(http, solicitud, sesion, ct);
        ExigirContexto(empresaId);
        if (dato.Id != id || !Coincide(dato, potreroId)) throw NoDisponible();
        return dato;
    }
    public async Task<CampaniaDto> CrearAsync(int empresaId, int establecimientoId, CrearCampaniaDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, true);
        await ExigirPotreroAsync(empresaId, establecimientoId, dto.PotreroId, ct);
        ExigirContexto(empresaId, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/campanias") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<CampaniaDto>(http, solicitud, sesion, ct, escritura: true);
        ExigirContexto(empresaId);
        if (!Coincide(dato, dto.PotreroId)) throw Incierto();
        return dato;
    }
    public async Task<CampaniaCultivoDto> AgregarCultivoAsync(int empresaId, int establecimientoId, int potreroId, int id, AgregarCultivoCampaniaDto dto, CancellationToken ct = default)
    {
        ExigirContexto(empresaId, true);
        await ObtenerAsync(empresaId, establecimientoId, potreroId, id, ct);
        ExigirContexto(empresaId, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, $"api/campanias/{id}/cultivos") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<CampaniaCultivoDto>(http, solicitud, sesion, ct, escritura: true);
        ExigirContexto(empresaId);
        if (dato.Id <= 0 || dato.CampaniaId != id || dato.CultivoId != dto.CultivoId) throw Incierto();
        return dato;
    }
    private async Task ExigirPotreroAsync(int empresaId, int establecimientoId, int potreroId, CancellationToken ct)
    {
        ExigirContexto(empresaId);
        var padre = await potreros.ObtenerAsync(empresaId, establecimientoId, potreroId, ct);
        ExigirContexto(empresaId);
        if (padre.Id != potreroId || padre.EstablecimientoId != establecimientoId) throw NoDisponible();
    }
    private void ExigirContexto(int empresaId, bool escritura = false)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId) throw NoDisponible();
        if (escritura && !sesion.PuedeGestionarCampanias) throw new ApiException("No tenés permiso para gestionar campañas.", HttpStatusCode.Forbidden);
    }
    private static bool Coincide(CampaniaDto c, int potreroId) => c.Id > 0 && c.PotreroId == potreroId && c.Cultivos.All(x => x.CampaniaId == c.Id && x.CultivoId > 0 && x.Id > 0);
    private static ApiException NoDisponible() => new("La campaña o sus padres no están disponibles en el contexto seleccionado.", HttpStatusCode.NotFound);
    private static ApiException Incierto() => new("No se pudo confirmar la operación en este contexto. Consultá el estado actual antes de volver a intentar.", resultadoIncierto: true);
}
