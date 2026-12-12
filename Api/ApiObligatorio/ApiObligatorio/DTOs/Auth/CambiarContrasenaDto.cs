using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.DTOs.Auth;
public sealed record CambiarContrasenaDto
{
    [Required(AllowEmptyStrings = true), MinLength(1)] public string PasswordActual { get; init; } = "";
    [Required(AllowEmptyStrings = true), MinLength(8), MaxLength(128)] public string PasswordNueva { get; init; } = "";
}

