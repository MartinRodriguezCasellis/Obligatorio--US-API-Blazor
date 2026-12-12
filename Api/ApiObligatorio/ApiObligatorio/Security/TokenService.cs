using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApiObligatorio.DTOs.Auth;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace ApiObligatorio.Security;
public sealed class TokenService(IOptions<JwtOpciones> opciones, TimeProvider reloj) : ITokenService
{
    public LoginRespuestaDto Crear(Usuario u)
    {
        var o = opciones.Value;
        var ahora = reloj.GetUtcNow();
        var fin = ahora.AddMinutes(o.ExpirationMinutes);
        var token = new JwtSecurityToken(o.Issuer, o.Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString(CultureInfo.InvariantCulture)),
             new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))],
            ahora.UtcDateTime, fin.UtcDateTime,
            new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(o.SigningKey)), SecurityAlgorithms.HmacSha256));
        return new LoginRespuestaDto(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", fin,
            new IdentidadDto(u.Id, u.NombreCompleto, u.Email));
    }
}

