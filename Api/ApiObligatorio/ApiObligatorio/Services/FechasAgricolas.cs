using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.Services;

internal static class FechasAgricolas
{
    private static readonly TimeZoneInfo Uruguay = TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");
    public static DateOnly FechaLocal(DateTime utc) => DateOnly.FromDateTime(
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Uruguay));
    public static DateTime NormalizarUtc(DateTimeOffset fecha)
    {
        var utc = fecha.UtcDateTime;
        return new DateTime(utc.Ticks - utc.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Utc);
    }
    public static void ValidarPeriodo(DateTimeOffset fecha, DateOnly inicio, DateOnly? fin, string campo)
    {
        var local = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(fecha, Uruguay).DateTime);
        if (local < inicio || fin.HasValue && local > fin.Value)
            throw new ValidationException(new ValidationResult("La fecha local de ocurrencia en Uruguay debe estar dentro del período de su campaña.", [campo]), null, null);
    }
}
