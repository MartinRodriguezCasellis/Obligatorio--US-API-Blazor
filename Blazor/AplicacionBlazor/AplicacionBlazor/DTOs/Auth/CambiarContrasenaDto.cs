using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Auth;

public sealed class CambiarContrasenaDto
{
    [Required(AllowEmptyStrings = true), MinLength(1)] public string PasswordActual { get; set; } = "";
    [Required(AllowEmptyStrings = true), MinLength(8), MaxLength(128)] public string PasswordNueva { get; set; } = "";
}
