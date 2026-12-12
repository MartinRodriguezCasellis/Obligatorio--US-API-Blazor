using ApiObligatorio.DTOs.Auth;
using ApiObligatorio.DTOs.Usuarios;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.AspNetCore.Identity;
namespace ApiObligatorio.Services;
public sealed class AuthService(IAccesoRepository repository, IPasswordHasher<Usuario> hasher, HashAusente ausente,
    ITokenService tokens, IUsuarioActual actual, IAuditoriaService auditoria) : IAuthService
{
    public async Task<LoginRespuestaDto?> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var u = await repository.PorEmailAsync(Credenciales.NormalizarEmail(dto.Email), ct);
        var valida = Verificar(u, dto.Password);
        return valida && u is { Activo: true } ? tokens.Crear(u) : null;
    }
    public async Task<MiAccesoDto> MeAsync(CancellationToken ct)
    {
        var u = await repository.PorIdAsync(actual.Id, ct);
        if (u is not { Activo: true }) throw new IdentidadNoDisponibleException();
        var general = await repository.EsGeneralAsync(u.Id, ct);
        var asignaciones = (await repository.AsignacionesAsync(u.Id, ct))
            .Where(a => a.Activo && a.Rol.Activo && a.Rol.Ambito == "Empresa" &&
                RolesSiga.EsEmpresarial(a.Rol.Nombre) && a.Empresa is { Activo: true }).ToList();
        var empresas = general ? await repository.EmpresasActivasAsync(ct) : asignaciones.Select(a => a.Empresa!).DistinctBy(e => e.Id).OrderBy(e => e.Id).ToList();
        return new MiAccesoDto(new IdentidadDto(u.Id, u.NombreCompleto, u.Email), general,
            empresas.Select(e => new EmpresaAccesibleDto(e.Id, e.Nombre, asignaciones.Where(a => a.EmpresaId == e.Id)
                .OrderBy(a => a.RolId).Select(a => new RolAccesibleDto(a.RolId, a.Rol.Nombre)).ToList())).ToList());
    }
    public async Task<bool> CambiarContrasenaAsync(CambiarContrasenaDto dto, CancellationToken ct)
    {
        try
        {
            await using var tx = await repository.IniciarTransaccionAsync(ct);
            var u = await repository.BloquearUsuarioAsync(actual.Id, ct);
            if (u is not { Activo: true }) throw new IdentidadNoDisponibleException();
            if (!Verificar(u, dto.PasswordActual)) return false;
            u.PasswordHash = hasher.HashPassword(u, dto.PasswordNueva);
            await repository.GuardarAsync(ct);
            await auditoria.CredencialActualizadaAsync(u.Id, ct);
            await tx.ConfirmarAsync(ct);
            return true;
        }
        catch (ConflictoPersistenciaAccesoException e)
        { throw new ConflictoAccesoException("La operación entró en conflicto con otra escritura. Vuelva a intentar.", e); }
    }
    public async Task<bool> RestablecerContrasenaAsync(int usuarioId, RestablecerContrasenaDto dto, CancellationToken ct)
    {
        try
        {
            await using var tx = await repository.IniciarTransaccionAsync(ct);
            var u = await repository.BloquearUsuarioAsync(usuarioId, ct);
            if (!await repository.EsGeneralAsync(actual.Id, ct)) throw new AccesoDenegadoException();
            if (u is null) return false;
            u.PasswordHash = hasher.HashPassword(u, dto.PasswordTemporal);
            await repository.GuardarAsync(ct);
            await auditoria.CredencialRestablecidaAsync(u.Id, actual.Id, ct);
            await tx.ConfirmarAsync(ct);
            return true;
        }
        catch (ConflictoPersistenciaAccesoException e)
        { throw new ConflictoAccesoException("La operación entró en conflicto con otra escritura. Vuelva a intentar.", e); }
    }
    private bool Verificar(Usuario? usuario, string password)
    {
        try { return hasher.VerifyHashedPassword(usuario ?? new Usuario(), usuario?.PasswordHash ?? ausente.Valor, password) != PasswordVerificationResult.Failed && usuario is not null; }
        catch (FormatException) { return false; }
    }
}

