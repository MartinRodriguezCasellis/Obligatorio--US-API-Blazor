using System.Text.Json;
using System.Text.Json.Serialization;
namespace ApiObligatorio.DTOs.Validaciones;

public sealed class FechaConOffsetConverter : JsonConverter<DateTimeOffset?>
{
    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType != JsonTokenType.String) throw Invalida();
        var texto = reader.GetString()!;
        var offset = texto.EndsWith('Z') || texto.Length >= 6 &&
            texto[^6] is '+' or '-' && texto[^3] == ':';
        if (!offset || !reader.TryGetDateTimeOffset(out var fecha)) throw Invalida();
        return fecha;
    }
    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        if (value is { } fecha) writer.WriteStringValue(fecha.ToUniversalTime());
        else writer.WriteNullValue();
    }
    private static JsonException Invalida() => new("Indique fecha/hora ISO 8601 con Z u offset explícito.");
}
