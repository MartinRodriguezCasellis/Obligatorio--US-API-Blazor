using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
namespace ApiObligatorio.DTOs.Fotografia;

public sealed record CrearFotografiaDto : IValidatableObject
{
    [Required] public IFormFile? Archivo { get; init; }
    [Range(1, int.MaxValue)] public int? EventoId { get; init; }
    [Range(1, int.MaxValue)] public int? EjecucionTareaId { get; init; }
    [Required] public string FechaHoraToma { get; init; } = null!;
    [Required] public string Latitud { get; init; } = null!;
    [Required] public string Longitud { get; init; } = null!;
    public Guid? ClaveCliente { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EventoId.HasValue == EjecucionTareaId.HasValue)
            yield return new("Indique exactamente un EventoId o EjecucionTareaId.", [nameof(EventoId), nameof(EjecucionTareaId)]);
        if (!TryFecha(FechaHoraToma, out _))
            yield return new("Indique fecha/hora ISO 8601 con Z u offset explícito, dentro del rango UTC de MySQL.", [nameof(FechaHoraToma)]);
        if (!TryCoordenada(Latitud, 90, out _))
            yield return new("Latitud requiere punto decimal, rango [-90,90] y hasta seis decimales.", [nameof(Latitud)]);
        if (!TryCoordenada(Longitud, 180, out _))
            yield return new("Longitud requiere punto decimal, rango [-180,180] y hasta seis decimales.", [nameof(Longitud)]);
    }
    public DateTimeOffset FechaValidada() => TryFecha(FechaHoraToma, out var fecha) ? fecha : throw new ValidationException("FechaHoraToma inválida.");
    public decimal LatitudValidada() => decimal.Parse(Latitud, CultureInfo.InvariantCulture);
    public decimal LongitudValidada() => decimal.Parse(Longitud, CultureInfo.InvariantCulture);

    private static bool TryCoordenada(string? texto, decimal limite, out decimal numero) =>
        decimal.TryParse(texto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out numero)
        && numero >= -limite && numero <= limite && decimal.Round(numero, 6) == numero;

    private static bool TryFecha(string? texto, out DateTimeOffset fecha)
    {
        fecha = default;
        if (texto is null || !Regex.IsMatch(texto, @"\A[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}(\.[0-9]+)?(Z|[+-][0-9]{2}:[0-9]{2})\z", RegexOptions.CultureInvariant)) return false;
        var punto = texto.IndexOf('.');
        if (punto >= 0) texto = texto[..punto] + texto[(texto.EndsWith('Z') ? texto.Length - 1 : texto.Length - 6)..];
        return DateTimeOffset.TryParseExact(texto, ["yyyy-MM-dd'T'HH:mm:ss'Z'", "yyyy-MM-dd'T'HH:mm:sszzz"],
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out fecha) && fecha.UtcDateTime.Year >= 1000;
    }
}
