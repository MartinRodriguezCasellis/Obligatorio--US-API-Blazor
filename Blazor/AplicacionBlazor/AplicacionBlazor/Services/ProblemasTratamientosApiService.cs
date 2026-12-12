using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using AplicacionBlazor.DTOs.Informe;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
namespace AplicacionBlazor.Services;

public sealed class ProblemasTratamientosApiService(HttpClient http, SesionWeb sesion) : IProblemasTratamientosApiService
{
    public async Task<ProblemasTratamientosDto> ConsultarAsync(int empresaId, ConsultaProblemasTratamientosDto consulta, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresaId, revision);
        var q = consulta with { };
        try { Validator.ValidateObject(q, new ValidationContext(q), true); }
        catch (ValidationException e) { throw new ApiException(e.Message, HttpStatusCode.BadRequest); }
        static string Fecha(DateOnly? fecha) => fecha!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var ruta = $"api/informes/empresas/{empresaId}/problemas-tratamientos?desde={Fecha(q.Desde)}&hasta={Fecha(q.Hasta)}&corte={Fecha(q.Corte)}&seccion={q.Seccion}&pagina={q.Pagina}&tamanoPagina={q.TamanoPagina}";
        if (q.EstablecimientoId is { } establecimiento) ruta += $"&establecimientoId={establecimiento}";
        if (q.PotreroId is { } potrero) ruta += $"&potreroId={potrero}";
        if (q.TareaReferenciaId is { } referencia) ruta += $"&tareaReferenciaId={referencia}";
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, ruta);
        var dato = await RespuestaApi.EnviarAsync<ProblemasTratamientosDto>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresaId, revision);
        var c = dato.Contexto;
        if (c.Empresa.Id != empresaId || c.Desde != q.Desde || c.Hasta != q.Hasta || c.Corte != q.Corte ||
            (q.EstablecimientoId.HasValue && c.Establecimiento?.Id != q.EstablecimientoId) ||
            (q.PotreroId.HasValue && c.Potrero?.Id != q.PotreroId) ||
            dato.Tareas.Any(t => t.Contexto.Empresa.Id != empresaId ||
                (q.EstablecimientoId.HasValue && t.Contexto.Establecimiento.Id != q.EstablecimientoId) ||
                (q.PotreroId.HasValue && t.Contexto.Potrero.Id != q.PotreroId)))
            throw ContextoRecursos.NoDisponible();
        var filas = dato.Frecuencias.Count + dato.Tratamientos.Count + dato.Tareas.Count;
        if (dato.Seccion != q.Seccion || dato.Pagina != q.Pagina || dato.TamanoPagina != q.TamanoPagina ||
            dato.Total < filas || filas > q.TamanoPagina ||
            (q.Seccion != "Frecuencias" && dato.Frecuencias.Count > 0) ||
            (q.Seccion != "Tratamientos" && dato.Tratamientos.Count > 0) || (q.Seccion != "Tareas" && dato.Tareas.Count > 0))
            throw new ApiException("No se pudo confirmar la página del informe.");
        return dato;
    }
}
