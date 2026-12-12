using System.Globalization;

namespace AplicacionBlazor.Services;

public static class FechasEventos
{
    private static readonly TimeZoneInfo Uruguay = TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");
    public static DateTimeOffset HoraUruguaya(DateTimeOffset instante) => TimeZoneInfo.ConvertTime(instante, Uruguay);
    public static string Desfase(TimeSpan valor) => $"UTC{(valor < TimeSpan.Zero ? "-" : "+")}{valor.Duration():hh\\:mm}";
    public static string Mostrar(DateTimeOffset instante)
    {
        var local = HoraUruguaya(instante);
        return $"{local.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)} ({Desfase(local.Offset)})";
    }
    public static IReadOnlyList<TimeSpan> DesfasesPosibles(DateTime local)
    {
        local = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (Uruguay.IsInvalidTime(local)) return [];
        return Uruguay.IsAmbiguousTime(local) ? Uruguay.GetAmbiguousTimeOffsets(local).OrderDescending().ToArray() : [Uruguay.GetUtcOffset(local)];
    }
    public static bool IntentarConvertir(DateTime? local, TimeSpan? elegido, out DateTimeOffset? instante, out string error)
    {
        instante = null;
        error = "La fecha y hora de ocurrencia son obligatorias.";
        if (local is null) return false;
        var hora = DateTime.SpecifyKind(local.Value, DateTimeKind.Unspecified);
        var posibles = DesfasesPosibles(hora);
        if (posibles.Count == 0) { error = "Esa hora no existió en Uruguay por un cambio de horario. Elegí otra hora."; return false; }
        if (posibles.Count > 1 && (elegido is null || !posibles.Contains(elegido.Value)))
        { error = "Esa hora ocurrió dos veces en Uruguay. Seleccioná cuál de las dos corresponde."; return false; }
        try
        {
            var fecha = new DateTimeOffset(hora, posibles.Count == 1 ? posibles[0] : elegido!.Value);
            if (fecha.UtcDateTime.Year < 1000) { error = "La fecha UTC debe corresponder al año 1000 o posterior."; return false; }
            instante = fecha;
            error = "";
            return true;
        }
        catch (ArgumentException) { error = "La fecha y hora quedan fuera del rango admitido."; return false; }
    }
}
