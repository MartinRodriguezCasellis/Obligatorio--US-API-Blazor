namespace ApiObligatorio.Security;

public sealed class JwtOpciones
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SigningKey { get; set; } = "";
    public int ExpirationMinutes { get; set; } = 60;
    public bool EsValida()
    {
        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience) || ExpirationMinutes is < 1 or > 1440) return false;
        try { return Convert.FromBase64String(SigningKey).Length >= 32; }
        catch (FormatException) { return false; }
    }
}

