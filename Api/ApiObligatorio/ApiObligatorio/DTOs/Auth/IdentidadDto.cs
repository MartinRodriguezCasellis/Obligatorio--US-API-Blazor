namespace ApiObligatorio.DTOs.Auth;
public sealed record IdentidadDto(int Id, string NombreCompleto, string Email);
public sealed record LoginRespuestaDto(string Token, string Tipo, DateTimeOffset VenceEnUtc, IdentidadDto Usuario);
public sealed record RolAccesibleDto(int RolId, string Nombre);
public sealed record EmpresaAccesibleDto(int EmpresaId, string Nombre, IReadOnlyList<RolAccesibleDto> Roles);
public sealed record MiAccesoDto(IdentidadDto Usuario, bool AdministradorGeneral, IReadOnlyList<EmpresaAccesibleDto> Empresas);

