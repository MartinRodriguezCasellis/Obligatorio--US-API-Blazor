namespace ApiObligatorio.Exceptions;
public sealed class ConflictoAccesoException(string mensaje, Exception? causa = null) : Exception(mensaje, causa);
public sealed class ConflictoPersistenciaAccesoException(Exception causa) : Exception("Conflicto de persistencia de accesos.", causa);
public sealed class AccesoDenegadoException() : Exception("No tiene permiso para administrar esta empresa.");
public sealed class IdentidadNoDisponibleException() : Exception("Identidad no disponible.");

