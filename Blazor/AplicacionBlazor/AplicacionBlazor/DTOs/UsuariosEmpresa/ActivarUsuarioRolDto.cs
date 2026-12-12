using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.UsuariosEmpresa;

public sealed class ActivarUsuarioRolDto
{
    [Required] public bool? Activo { get; set; }
}
