namespace AplicacionBlazor.DTOs.UsuariosEmpresa;

public sealed record AsignacionEmpresaDto(int RolId, string Nombre, bool Activo, bool RolActivo);
public sealed record UsuarioEmpresaDto(int UsuarioId, string NombreCompleto, string Email, bool Activo, IReadOnlyList<AsignacionEmpresaDto> Roles);
public sealed record RolAsignableDto(int RolId, string Nombre);
public sealed record IncorporacionUsuarioDto(int UsuarioId, int EmpresaId, int RolId, bool UsuarioCreado, string Resultado);
