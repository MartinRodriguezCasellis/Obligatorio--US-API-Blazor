namespace AplicacionBlazor.Estado;

public sealed class EdicionPendiente
{
    public bool Modificada { get; private set; }
    public bool Guardando { get; private set; }
    public event Action? Cambio;

    public void Actualizar(bool modificada, bool guardando = false)
    {
        Modificada = modificada;
        Guardando = guardando;
        Cambio?.Invoke();
    }
}
