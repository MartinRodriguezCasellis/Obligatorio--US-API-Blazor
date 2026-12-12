using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.DTOs.Usuarios;
public sealed record IncorporacionUsuarioDto(int UsuarioId, int EmpresaId, int RolId, bool UsuarioCreado, string Resultado);
public sealed record AsignacionEmpresaDto(int RolId, string Nombre, bool Activo, bool RolActivo);
public sealed record UsuarioEmpresaDto(int UsuarioId, string NombreCompleto, string Email, bool Activo, IReadOnlyList<AsignacionEmpresaDto> Roles);
public sealed record ActivarUsuarioRolDto
{
    [Required] public bool? Activo { get; init; }
}

