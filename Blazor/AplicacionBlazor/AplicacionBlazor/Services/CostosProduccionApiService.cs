using System.ComponentModel.DataAnnotations;
using System.Net;
using AplicacionBlazor.DTOs.Informe;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
namespace AplicacionBlazor.Services;

public sealed class CostosProduccionApiService(HttpClient http, SesionWeb sesion) : ICostosProduccionApiService
{
    public async Task<CostosProduccionDto> ConsultarAsync(int empresaId, int establecimientoId, int potreroId, int campaniaId,
        ConsultaCostosProduccionDto consulta, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresaId, revision);
        if (establecimientoId <= 0 || potreroId <= 0 || campaniaId <= 0) throw NoDisponible();
        try { Validator.ValidateObject(consulta, new ValidationContext(consulta), true); }
        catch (ValidationException e) { throw new ApiException(e.Message, HttpStatusCode.BadRequest); }
        var ruta = $"api/informes/campanias/{campaniaId}/costos-produccion?seccion={consulta.Seccion}&pagina={consulta.Pagina}&tamanoPagina={consulta.TamanoPagina}";
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, ruta);
        var dato = await RespuestaApi.EnviarAsync<CostosProduccionDto>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresaId, revision);
        if (dato.Contexto.Empresa.Id != empresaId || dato.Contexto.Establecimiento.Id != establecimientoId ||
            dato.Contexto.Potrero.Id != potreroId || dato.Contexto.CampaniaId != campaniaId) throw NoDisponible();
        var filas = dato.Tareas.Count + dato.Cosechas.Count + dato.Cultivos.Count;
        if (dato.Seccion != consulta.Seccion || dato.Pagina != consulta.Pagina || dato.TamanoPagina != consulta.TamanoPagina ||
            dato.Total < filas || filas > consulta.TamanoPagina) throw new ApiException("No se pudo confirmar la página del informe.");
        return dato;
    }
    private static ApiException NoDisponible() => new("La campaña no está disponible en el contexto seleccionado.", HttpStatusCode.NotFound);
}
