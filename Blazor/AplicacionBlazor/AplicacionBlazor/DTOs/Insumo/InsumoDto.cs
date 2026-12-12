namespace AplicacionBlazor.DTOs.Insumo;

public sealed record InsumoDto(int Id, int EmpresaId, string Nombre, string UnidadMedida, bool Activo);
