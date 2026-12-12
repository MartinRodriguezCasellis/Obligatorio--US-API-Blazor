namespace AplicacionBlazor.DTOs.Contratista;

public sealed record ContratistaDto(int Id, int EmpresaId, string NombreORazonSocial, string? DocumentoORut, string? Telefono, bool Activo);
