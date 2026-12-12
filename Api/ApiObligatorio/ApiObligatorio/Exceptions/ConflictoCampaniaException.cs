namespace ApiObligatorio.Exceptions;

public sealed class ConflictoCampaniaException(string mensaje, Exception? causa = null) : Exception(mensaje, causa);

