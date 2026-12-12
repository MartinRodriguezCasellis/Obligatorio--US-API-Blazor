using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.UsuariosEmpresa;

public sealed class IncorporarUsuarioDto
{
    private string _email = "";
    [Required(ErrorMessage = "Ingresá el email."), StringLength(254, ErrorMessage = "El email admite hasta 254 caracteres."), EmailAddress(ErrorMessage = "El email no es válido.")]
    public string Email { get => _email; set => _email = value?.Trim() ?? ""; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un rol.")]
    public int RolId { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Password { get; set; }
}
