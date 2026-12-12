namespace ApiObligatorio.Exceptions;

public sealed class ConflictoCatalogoException(string mensaje) : Exception(mensaje);
