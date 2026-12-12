using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Auth;

public sealed class LoginDto
{
    private string _email = "";
    [Required(ErrorMessage = "Ingresá tu email."), StringLength(254), EmailAddress(ErrorMessage = "El email no es válido.")]
    public string Email { get => _email; set => _email = value?.Trim() ?? ""; }
    [Required(AllowEmptyStrings = true, ErrorMessage = "Ingresá tu contraseña."), MinLength(1, ErrorMessage = "Ingresá tu contraseña.")]
    public string Password { get; set; } = "";
}

public sealed record IdentidadDto(int Id, string NombreCompleto, string Email);
public sealed record LoginRespuestaDto(string Token, string Tipo, DateTimeOffset VenceEnUtc, IdentidadDto Usuario);
public sealed record RolAccesibleDto(int RolId, string Nombre);
public sealed record EmpresaAccesibleDto(int EmpresaId, string Nombre, IReadOnlyList<RolAccesibleDto> Roles);
public sealed record MiAccesoDto(IdentidadDto Usuario, bool AdministradorGeneral, IReadOnlyList<EmpresaAccesibleDto> Empresas);
