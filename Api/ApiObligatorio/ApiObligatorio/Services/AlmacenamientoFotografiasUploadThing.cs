using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ApiObligatorio.Interfaces;

namespace ApiObligatorio.Services;

public sealed class AlmacenamientoFotografiasUploadThing(HttpClient http, IConfiguration configuracion,
    ILogger<AlmacenamientoFotografiasUploadThing> logger) : IAlmacenamientoFotografias
{
    private sealed record Configuracion(string ApiKey, string AppId);
    private sealed record Preparada(Uri UrlSubida, byte[] Bytes, string Nombre, string Tipo);
    private readonly Dictionary<FotografiaPendiente, Preparada> _nuevas = [];
    private Configuracion? _configuracion;

    public async Task<FotografiaPendiente> PrepararAsync(Stream original, string extension, CancellationToken ct)
    {
        if (extension is not (".jpg" or ".png")) throw new ArgumentException("Formato no permitido.", nameof(extension));
        var config = ObtenerConfiguracion();
        var bytes = await LeerAcotadoAsync(original, ct);
        var nombre = Guid.NewGuid().ToString("N") + extension;
        var tipo = extension == ".png" ? "image/png" : "image/jpeg";
        using var request = SolicitudApi("v7/prepareUpload", new {
            fileName = nombre, fileSize = bytes.Length, fileType = tipo, acl = "public-read" }, config);
        using var respuesta = await EnviarAsync(request, ct);
        ExigirExito(respuesta);
        try
        {
            using var json = JsonDocument.Parse(await LeerAcotadoAsync(await respuesta.Content.ReadAsStreamAsync(ct), ct));
            var clave = json.RootElement.GetProperty("key").GetString()!;
            ValidarClave(clave);
            var url = new Uri(json.RootElement.GetProperty("url").GetString()!, UriKind.Absolute);
            if (url.Scheme != Uri.UriSchemeHttps || url.Port != 443 || url.UserInfo.Length != 0 || url.Fragment.Length != 0 ||
                !url.Host.EndsWith(".ingest.uploadthing.com", StringComparison.OrdinalIgnoreCase) ||
                Uri.UnescapeDataString(url.AbsolutePath) != "/" + clave || string.IsNullOrEmpty(url.Query))
                throw new InvalidOperationException();
            var archivo = new FotografiaPendiente(clave);
            _nuevas.Add(archivo, new(url, bytes, nombre, tipo));
            return archivo;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw new OperationCanceledException(ct); }
        catch (Exception) { throw ErrorProveedor(); }
    }

    public async Task SubirAsync(FotografiaPendiente archivo, CancellationToken ct)
    {
        if (!_nuevas.TryGetValue(archivo, out var preparada) || archivo.Publicada)
            throw new InvalidOperationException("La referencia no pertenece a una carga nueva pendiente.");
        using var formulario = new MultipartFormDataContent();
        var contenido = new ByteArrayContent(preparada.Bytes);
        contenido.Headers.ContentType = new MediaTypeHeaderValue(preparada.Tipo);
        formulario.Add(contenido, "file", preparada.Nombre);
        using var request = new HttpRequestMessage(HttpMethod.Put, preparada.UrlSubida) { Content = formulario };
        ct.ThrowIfCancellationRequested();
        try
        {
            using var respuesta = await EnviarAsync(request, ct);
            ExigirExito(respuesta);
            archivo.Publicada = true;
            ct.ThrowIfCancellationRequested();
        }
        catch
        {
            if (!archivo.Publicada)
                logger.LogWarning("Subida sin confirmación para {ClaveArchivo}; conservar cualquier archivo y revisar el proveedor.", archivo.ClaveArchivo);
            throw;
        }
        finally { _nuevas[archivo] = preparada with { Bytes = [] }; }
    }

    public async Task BorrarNuevoAsync(FotografiaPendiente archivo)
    {
        if (!_nuevas.ContainsKey(archivo)) throw new InvalidOperationException("No se puede compensar una referencia ajena a la operación.");
        if (!archivo.Publicada) return;
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        using var request = SolicitudApi("v6/deleteFiles", new { fileKeys = new[] { archivo.ClaveArchivo } }, ObtenerConfiguracion());
        using var respuesta = await EnviarAsync(request, limite.Token);
        ExigirExito(respuesta);
        try
        {
            using var json = JsonDocument.Parse(await LeerAcotadoAsync(await respuesta.Content.ReadAsStreamAsync(limite.Token), limite.Token));
            if (!json.RootElement.GetProperty("success").GetBoolean() || json.RootElement.GetProperty("deletedCount").GetInt32() != 1)
                throw new InvalidOperationException();
            _nuevas.Remove(archivo);
        }
        catch (Exception) { throw ErrorProveedor(); }
    }

    public string ObtenerUrl(string claveArchivo)
    {
        ValidarClave(claveArchivo);
        return $"https://{ObtenerConfiguracion().AppId}.ufs.sh/f/{Uri.EscapeDataString(claveArchivo)}";
    }

    public async Task<Stream> AbrirAsync(string claveArchivo, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ObtenerUrl(claveArchivo));
        using var respuesta = await EnviarAsync(request, ct);
        ExigirExito(respuesta);
        try { return new MemoryStream(await LeerAcotadoAsync(await respuesta.Content.ReadAsStreamAsync(ct), ct), writable: false); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw new OperationCanceledException(ct); }
        catch (Exception) { throw ErrorProveedor(); }
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpRequestMessage request, CancellationToken ct)
    {
        try { return await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw new OperationCanceledException(ct); }
        catch (Exception) { throw ErrorProveedor(); }
    }
    private static HttpRequestMessage SolicitudApi(string ruta, object datos, Configuracion config)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.uploadthing.com/" + ruta) { Content = JsonContent.Create(datos) };
        request.Headers.Add("x-uploadthing-api-key", config.ApiKey);
        return request;
    }
    private static void ExigirExito(HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode) throw ErrorProveedor();
    }
    private static IOException ErrorProveedor() => new("No se pudo completar la operación con el almacenamiento de fotografías.");
    private Configuracion ObtenerConfiguracion()
    {
        if (_configuracion is not null) return _configuracion;
        try
        {
            var token = configuracion["UploadThing:Token"];
            if (string.IsNullOrWhiteSpace(token) || token.Length > 16384) throw new FormatException();
            using var json = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(token)));
            var apiKey = json.RootElement.GetProperty("apiKey").GetString()!;
            var appId = json.RootElement.GetProperty("appId").GetString()!;
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Any(c => c < 33 || c > 126) ||
                appId is null || !Regex.IsMatch(appId, @"\A[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\z", RegexOptions.CultureInvariant))
                throw new FormatException();
            return _configuracion = new(apiKey, appId);
        }
        catch (Exception) { throw new InvalidOperationException("Configure UploadThing:Token con el token válido de su propia aplicación UploadThing."); }
    }
    private static void ValidarClave(string? clave)
    {
        if (clave is null || clave.Length > 255 || !Regex.IsMatch(clave, @"\A[A-Za-z0-9_-]+(?:\.[A-Za-z0-9]+)?\z", RegexOptions.CultureInvariant))
            throw new InvalidOperationException("Referencia de archivo no válida.");
    }
    private static async Task<byte[]> LeerAcotadoAsync(Stream entrada, CancellationToken ct)
    {
        using var memoria = new MemoryStream();
        var bloque = new byte[65536]; int leidos;
        while ((leidos = await entrada.ReadAsync(bloque, ct)) > 0)
        {
            if (memoria.Length + leidos > FotografiaService.MaximoBytes) throw ErrorProveedor();
            memoria.Write(bloque, 0, leidos);
        }
        if (memoria.Length == 0) throw ErrorProveedor();
        return memoria.ToArray();
    }
}
