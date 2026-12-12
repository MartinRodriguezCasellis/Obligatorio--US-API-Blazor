using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
namespace ApiObligatorio.Security;
public sealed class UsuarioActual(IHttpContextAccessor accessor) : IUsuarioActual
{
    public int Id => accessor.HttpContext?.User is { Identity.IsAuthenticated: true } user &&
        int.TryParse(user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var id) && id > 0
        ? id : throw new IdentidadNoDisponibleException();
}

