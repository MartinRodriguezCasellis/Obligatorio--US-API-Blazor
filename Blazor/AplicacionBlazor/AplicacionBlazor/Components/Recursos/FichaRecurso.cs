namespace AplicacionBlazor.Components.Recursos;

public sealed record FichaRecurso(int Id, int EmpresaId, string Nombre, bool Activo,
    string? DocumentoORut = null, string? Telefono = null, string? UnidadMedida = null, string? Identificacion = null);
