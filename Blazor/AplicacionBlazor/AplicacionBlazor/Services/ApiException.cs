using System.Net;
namespace AplicacionBlazor.Services;

public sealed class ApiException(string mensaje, HttpStatusCode? estado = null,
    IReadOnlyDictionary<string, string[]>? errores = null, bool resultadoIncierto = false) : Exception(mensaje)
{
    public HttpStatusCode? Estado { get; } = estado;
    public IReadOnlyDictionary<string, string[]> Errores { get; } = errores ?? new Dictionary<string, string[]>();
    public bool ResultadoIncierto { get; } = resultadoIncierto;
}
