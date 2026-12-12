namespace AplicacionBlazor.DTOs.Maquinaria;

public sealed record MaquinariaDto(int Id, int EmpresaId, string Nombre, string? Identificacion, bool Activo);
