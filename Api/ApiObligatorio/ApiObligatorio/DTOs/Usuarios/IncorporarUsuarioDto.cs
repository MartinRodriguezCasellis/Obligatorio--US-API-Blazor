using System.ComponentModel.DataAnnotations;
using ApiObligatorio.Security;
namespace ApiObligatorio.DTOs.Usuarios;
public sealed record IncorporarUsuarioDto
{
    [Required, StringLength(254), EmailSiga(ErrorMessage = "Email inválido.")]
    public string Email { get; init; } = "";
    [Range(1, int.MaxValue)] public int RolId { get; init; }
    public string? NombreCompleto { get; init; }
    public string? Password { get; init; }
}

