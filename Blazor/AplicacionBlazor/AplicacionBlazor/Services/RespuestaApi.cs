using System.Net;
using System.Text.Json;
using System.Net.Http.Headers;
using AplicacionBlazor.Estado;

namespace AplicacionBlazor.Services;

internal static class RespuestaApi
{
    public static async Task<T> EnviarAsync<T>(HttpClient http, HttpRequestMessage solicitud,
        SesionWeb? sesion, CancellationToken ct, bool escritura = false)
    {
        using var respuesta = await EnviarRespuestaAsync(http, solicitud, sesion, ct, escritura, alta: solicitud.Method == HttpMethod.Post);
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken: ct)
                ?? throw new JsonException();
        }
        catch (JsonException) { throw new ApiException(escritura
            ? "La API respondió, pero no pudimos confirmar el alta. Consultá el listado antes de volver a guardar."
            : "La API devolvió una respuesta que no pudimos interpretar.", resultadoIncierto: escritura); }
    }

    public static async Task EnviarSinContenidoAsync(HttpClient http, HttpRequestMessage solicitud,
        SesionWeb sesion, CancellationToken ct)
    {
        using var respuesta = await EnviarRespuestaAsync(http, solicitud, sesion, ct, escritura: true);
    }

    private static async Task<HttpResponseMessage> EnviarRespuestaAsync(HttpClient http, HttpRequestMessage solicitud,
        SesionWeb? sesion, CancellationToken ct, bool escritura, bool alta = false)
    {
        var revision = sesion?.Revision;
        if (sesion is not null)
        {
            var token = sesion.ObtenerToken();
            if (token is null) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        HttpResponseMessage? respuesta = null;
        try
        {
            respuesta = await http.SendAsync(solicitud, ct);
            if (!respuesta.IsSuccessStatusCode)
            {
                if (respuesta.StatusCode == HttpStatusCode.Unauthorized && sesion?.Revision == revision)
                    sesion?.Cerrar("La sesión ya no es válida. Ingresá nuevamente.");
                throw await ErrorAsync(respuesta, escritura, alta, ct);
            }
            return respuesta;
        }
        catch (HttpRequestException) { respuesta?.Dispose(); throw Conexion(escritura, alta); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { respuesta?.Dispose(); throw Conexion(escritura, alta); }
        catch { respuesta?.Dispose(); throw; }
    }

    private static ApiException Conexion(bool escritura, bool alta) => new(escritura
        ? alta ? "No se pudo confirmar el alta por un problema de conexión. Consultá el listado antes de volver a guardar."
            : "No se pudo confirmar la operación por un problema de conexión. Consultá el estado antes de volver a intentar."
        : "No se pudo conectar con la API. Comprobá que esté iniciada e intentá nuevamente.", resultadoIncierto: escritura);

    private static async Task<ApiException> ErrorAsync(HttpResponseMessage respuesta, bool escritura, bool alta, CancellationToken ct)
    {
        var mensaje = respuesta.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Email o contraseña incorrectos, o sesión no válida.",
            HttpStatusCode.Forbidden => "No tenés permiso para realizar esta operación.",
            HttpStatusCode.NotFound => "La empresa o el recurso ya no está disponible.",
            HttpStatusCode.Conflict => "Los datos entraron en conflicto. Revisá el contexto antes de continuar.",
            HttpStatusCode.TooManyRequests => "Se alcanzó el límite de intentos. Esperá un minuto antes de volver a ingresar.",
            HttpStatusCode.BadRequest => "Revisá los datos indicados en el formulario.",
            _ => "La API no pudo completar la operación. Intentá nuevamente más tarde."
        };
        Dictionary<string, string[]>? errores = null;
        if (respuesta.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
        {
            try
            {
                using var documento = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
                if (documento.RootElement.TryGetProperty("errors", out var campos))
                    errores = campos.Deserialize<Dictionary<string, string[]>>();
                if (documento.RootElement.TryGetProperty("detail", out var detalle) && detalle.ValueKind == JsonValueKind.String)
                    mensaje = detalle.GetString() ?? mensaje;
                else if ((respuesta.StatusCode == HttpStatusCode.Conflict || errores is null || errores.Count == 0) && documento.RootElement.TryGetProperty("title", out var titulo) && titulo.ValueKind == JsonValueKind.String)
                    mensaje = titulo.GetString() ?? mensaje;
            }
            catch (JsonException) { }
        }
        var incierto = escritura && (int)respuesta.StatusCode >= 500;
        if (incierto) mensaje = alta ? "No se pudo confirmar el alta. Consultá el listado antes de volver a guardar."
            : "No se pudo confirmar la operación. Consultá el estado antes de volver a intentar.";
        return new(mensaje, respuesta.StatusCode, errores, incierto);
    }
}
