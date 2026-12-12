namespace AplicacionBlazor.Services;

public sealed class OpcionesMapa
{
    public string UrlFondo { get; set; } = "https://tile.openstreetmap.org/{z}/{x}/{y}.png";
    public string Atribucion { get; set; } = "&copy; <a href=\"https://www.openstreetmap.org/copyright\">OpenStreetMap</a> contributors";
}
