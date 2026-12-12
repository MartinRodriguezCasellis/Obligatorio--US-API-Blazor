namespace ApiObligatorio.Interfaces;

public sealed class FotografiaPendiente(string claveArchivo)
{
    public string ClaveArchivo { get; } = claveArchivo;
    public bool Publicada { get; internal set; }
}

public interface IAlmacenamientoFotografias
{
    Task<FotografiaPendiente> PrepararAsync(Stream original, string extension, CancellationToken ct);
    Task SubirAsync(FotografiaPendiente archivo, CancellationToken ct);
    Task BorrarNuevoAsync(FotografiaPendiente archivo);
    Task<Stream> AbrirAsync(string claveArchivo, CancellationToken ct);
    string ObtenerUrl(string claveArchivo);
}
