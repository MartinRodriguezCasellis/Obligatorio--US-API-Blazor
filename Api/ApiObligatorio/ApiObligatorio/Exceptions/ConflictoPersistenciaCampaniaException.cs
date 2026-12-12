namespace ApiObligatorio.Exceptions;

public sealed class ConflictoPersistenciaCampaniaException(Exception causa)
    : Exception("La escritura de campaña entró en conflicto con otra operación.", causa);

