namespace AplicacionBlazor.Components.Catalogos;

public sealed record RegistroCatalogo(int Id, string Nombre, bool Activo, string? Categoria = null, string? Codigo = null);
