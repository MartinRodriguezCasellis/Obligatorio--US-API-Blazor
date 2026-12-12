using System.ComponentModel.DataAnnotations;
namespace ApiObligatorio.DTOs.Usuarios;
public sealed record RestablecerContrasenaDto
{
    [Required(AllowEmptyStrings = true), MinLength(8), MaxLength(128)]
    public string PasswordTemporal { get; init; } = "";
}
