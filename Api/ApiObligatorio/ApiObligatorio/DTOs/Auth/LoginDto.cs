using System.ComponentModel.DataAnnotations;
using ApiObligatorio.Security;
namespace ApiObligatorio.DTOs.Auth;
public sealed record LoginDto
{
    [Required, StringLength(254), EmailSiga(ErrorMessage = "Email inválido.")]
    public string Email { get; init; } = "";
    [Required(AllowEmptyStrings = true), MinLength(1)]
    public string Password { get; init; } = "";
}

