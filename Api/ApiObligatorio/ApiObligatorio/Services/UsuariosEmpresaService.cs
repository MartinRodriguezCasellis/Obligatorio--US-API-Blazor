using ApiObligatorio.DTOs.Usuarios;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.AspNetCore.Identity;
namespace ApiObligatorio.Services;
public sealed class UsuariosEmpresaService(IAccesoRepository repository, IPasswordHasher<Usuario> hasher,
    IUsuarioActual actual, IAuditoriaService auditoria) : IUsuariosEmpresaService
{
    public async Task<IncorporacionUsuarioDto> IncorporarAsync(int empresaId, IncorporarUsuarioDto dto, CancellationToken ct)
    {
        try
        {
            await using var tx = await repository.IniciarTransaccionAsync(ct);
            await repository.BloquearEmpresaAsync(empresaId, ct);
            await ExigirPermiso(empresaId, ct);
            var rol = await ValidarRol(dto.RolId, ct);
            var u = await repository.PorEmailAsync(Credenciales.NormalizarEmail(dto.Email), ct);
            var creado = u is null;
            if (creado)
            {
                Credenciales.ValidarAlta(dto.NombreCompleto, dto.Password);
                u = new Usuario { Email = Credenciales.NormalizarEmail(dto.Email), NombreCompleto = dto.NombreCompleto!, Activo = true };
                u.PasswordHash = hasher.HashPassword(u, dto.Password!);
                repository.AgregarUsuario(u);
                await repository.GuardarAsync(ct);
                await auditoria.AltaUsuarioAsync(u, actual.Id, false, ct);
            }
            else if (!u!.Activo)
                throw new ConflictoAccesoException("La cuenta existente está inactiva; no se puede incorporar ni reactivar desde la empresa.");
            var asignacion = await repository.AsignacionAsync(empresaId, u!.Id, rol.Id, ct);
            var resultado = "YaActiva";
            if (asignacion is null)
            {
                asignacion = new UsuarioRol { EmpresaId = empresaId, UsuarioId = u.Id, RolId = rol.Id, Activo = true };
                repository.AgregarAsignacion(asignacion);
                await repository.GuardarAsync(ct);
                await auditoria.AsignacionAsync(asignacion, actual.Id, null, false, ct);
                resultado = "Creada";
            }
            else if (!asignacion.Activo)
            {
                asignacion.Activo = true;
                await repository.GuardarAsync(ct);
                await auditoria.AsignacionAsync(asignacion, actual.Id, false, false, ct);
                resultado = "Reactivada";
            }
            var respuesta = new IncorporacionUsuarioDto(u.Id, empresaId, rol.Id, creado, resultado);
            await tx.ConfirmarAsync(ct);
            return respuesta;
        }
        catch (ConflictoPersistenciaAccesoException e)
        { throw new ConflictoAccesoException("La operación entró en conflicto con otra escritura. Vuelva a intentar.", e); }
    }
    public async Task<IReadOnlyList<UsuarioEmpresaDto>> ListarAsync(int empresaId, CancellationToken ct)
    {
        await ExigirPermiso(empresaId, ct);
        return (await repository.MiembrosAsync(empresaId, ct)).GroupBy(a => a.UsuarioId).Select(Mapear).ToList();
    }
    public async Task<IReadOnlyList<RolAsignableDto>> ListarRolesAsignablesAsync(int empresaId, CancellationToken ct)
    {
        await ExigirPermiso(empresaId, ct);
        return (await repository.RolesAsync(ct)).Where(EsRolAsignable)
            .Select(rol => new RolAsignableDto(rol.Id, rol.Nombre)).ToList();
    }
    public async Task<UsuarioEmpresaDto?> ObtenerAsync(int empresaId, int usuarioId, CancellationToken ct)
    {
        await ExigirPermiso(empresaId, ct);
        var miembros = (await repository.MiembrosAsync(empresaId, ct)).Where(a => a.UsuarioId == usuarioId).ToList();
        return miembros.Count == 0 ? null : Mapear(miembros.GroupBy(a => a.UsuarioId).Single());
    }
    public async Task<bool> ActivarRolAsync(int empresaId, int usuarioId, int rolId, bool activo, CancellationToken ct)
    {
        try
        {
            await using var tx = await repository.IniciarTransaccionAsync(ct);
            await repository.BloquearEmpresaAsync(empresaId, ct);
            await ExigirPermiso(empresaId, ct);
            var a = await repository.AsignacionAsync(empresaId, usuarioId, rolId, ct);
            if (a is null) return false;
            var rol = await ValidarRol(rolId, ct);
            var usuario = await repository.PorIdAsync(usuarioId, ct);
            if (usuario is not { Activo: true }) throw new ConflictoAccesoException("La cuenta está inactiva.");
            if (a.Activo != activo)
            {
                if (!activo && rol.Nombre == RolesSiga.AdministradorEmpresa &&
                    await repository.AdministradoresVigentesAsync(empresaId, ct) <= 1)
                    throw new ConflictoAccesoException("No se puede inactivar al último AdministradorEmpresa vigente.");
                var antes = a.Activo;
                a.Activo = activo;
                await repository.GuardarAsync(ct);
                await auditoria.AsignacionAsync(a, actual.Id, antes, false, ct);
            }
            await tx.ConfirmarAsync(ct);
            return true;
        }
        catch (ConflictoPersistenciaAccesoException e)
        { throw new ConflictoAccesoException("La operación entró en conflicto con otra escritura. Vuelva a intentar.", e); }
    }
    private async Task ExigirPermiso(int empresaId, CancellationToken ct)
    {
        if (!await repository.PuedeAdministrarAsync(actual.Id, empresaId, ct)) throw new AccesoDenegadoException();
    }
    private async Task<Rol> ValidarRol(int id, CancellationToken ct)
    {
        var rol = await repository.RolPorIdAsync(id, ct);
        if (rol is null || !EsRolAsignable(rol))
            throw Credenciales.Invalido("El rol debe ser empresarial, estar activo y pertenecer a los roles definidos.", "RolId");
        return rol;
    }
    private static bool EsRolAsignable(Rol rol) =>
        rol.Activo && rol.Ambito == "Empresa" && RolesSiga.EsEmpresarial(rol.Nombre);
    private static UsuarioEmpresaDto Mapear(IGrouping<int, UsuarioRol> grupo)
    {
        var u = grupo.First().Usuario;
        return new UsuarioEmpresaDto(u.Id, u.NombreCompleto, u.Email, u.Activo,
            grupo.OrderBy(a => a.RolId).Select(a => new AsignacionEmpresaDto(a.RolId, a.Rol.Nombre, a.Activo, a.Rol.Activo)).ToList());
    }
}

