using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.UsuariosEmpresa;

public sealed class RestablecerContrasenaDto
{
    [Required(AllowEmptyStrings = true), MinLength(8), MaxLength(128)] public string PasswordTemporal { get; set; } = "";
}
