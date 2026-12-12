using System.Data;
using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;
public sealed class AccesoRepository(SigaDbContext db) : IAccesoRepository
{
    public async Task<ITransaccionAcceso> IniciarTransaccionAsync(CancellationToken ct) =>
        new Transaccion(await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct));
    public Task<Usuario?> PorEmailAsync(string email, CancellationToken ct) => db.Usuarios.SingleOrDefaultAsync(u => u.Email == email, ct);
    public Task<Usuario?> PorIdAsync(int id, CancellationToken ct) => db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);
    public Task<Usuario?> BloquearUsuarioAsync(int id, CancellationToken ct) =>
        Resolver(async () => (await db.Usuarios.FromSqlInterpolated($"SELECT * FROM `Usuario` WHERE `Id`={id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public Task<Empresa?> BloquearEmpresaAsync(int id, CancellationToken ct) =>
        Resolver(async () => (await db.Empresas.FromSqlInterpolated($"SELECT * FROM `Empresa` WHERE `Id`={id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public Task<Rol?> BloquearRolAsync(int id, CancellationToken ct) =>
        Resolver(async () => (await db.Roles.FromSqlInterpolated($"SELECT * FROM `Rol` WHERE `Id`={id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public Task<Rol?> RolPorIdAsync(int id, CancellationToken ct) => db.Roles.SingleOrDefaultAsync(r => r.Id == id, ct);
    public Task<Rol?> RolPorNombreAsync(string nombre, CancellationToken ct) => db.Roles.SingleOrDefaultAsync(r => r.Nombre == nombre, ct);
    public async Task<IReadOnlyList<Rol>> RolesAsync(CancellationToken ct) =>
        await db.Roles.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);
    public Task<bool> EsGeneralAsync(int id, CancellationToken ct) => db.UsuariosRoles.AnyAsync(a =>
        a.UsuarioId == id && a.Usuario.Activo && a.Activo && a.Rol.Activo && a.EmpresaId == null &&
        a.Rol.Nombre == RolesSiga.AdministradorGeneral && a.Rol.Ambito == "Plataforma", ct);
    public Task<bool> PuedeAdministrarAsync(int id, int empresaId, CancellationToken ct) => db.Empresas.AnyAsync(e =>
        e.Id == empresaId && e.Activo && db.UsuariosRoles.Any(a => a.UsuarioId == id && a.Usuario.Activo &&
        a.Activo && a.Rol.Activo && (
            (a.Rol.Nombre == RolesSiga.AdministradorGeneral && a.Rol.Ambito == "Plataforma" && a.EmpresaId == null) ||
            (a.Rol.Nombre == RolesSiga.AdministradorEmpresa && a.Rol.Ambito == "Empresa" && a.EmpresaId == empresaId))), ct);
    public async Task<IReadOnlyList<Empresa>> EmpresasActivasAsync(CancellationToken ct) =>
        await db.Empresas.AsNoTracking().Where(e => e.Activo).OrderBy(e => e.Id).ToListAsync(ct);
    public async Task<IReadOnlyList<UsuarioRol>> AsignacionesAsync(int id, CancellationToken ct) =>
        await db.UsuariosRoles.AsNoTracking().Include(a => a.Rol).Include(a => a.Empresa).Where(a => a.UsuarioId == id).ToListAsync(ct);
    public async Task<IReadOnlyList<UsuarioRol>> MiembrosAsync(int empresaId, CancellationToken ct) =>
        await db.UsuariosRoles.AsNoTracking().Include(a => a.Usuario).Include(a => a.Rol)
            .Where(a => a.EmpresaId == empresaId && a.Rol.Ambito == "Empresa").OrderBy(a => a.UsuarioId).ThenBy(a => a.RolId).ToListAsync(ct);
    public Task<UsuarioRol?> AsignacionAsync(int empresaId, int usuarioId, int rolId, CancellationToken ct) =>
        db.UsuariosRoles.SingleOrDefaultAsync(a => a.EmpresaId == empresaId && a.UsuarioId == usuarioId && a.RolId == rolId, ct);
    public Task<int> AdministradoresVigentesAsync(int empresaId, CancellationToken ct) =>
        db.UsuariosRoles.CountAsync(a => a.EmpresaId == empresaId && a.Activo && a.Usuario.Activo && a.Rol.Activo &&
            a.Rol.Nombre == RolesSiga.AdministradorEmpresa && a.Rol.Ambito == "Empresa", ct);
    public Task<bool> GeneralInicializadoAsync(CancellationToken ct) =>
        db.UsuariosRoles.AnyAsync(a => a.EmpresaId == null && a.Rol.Nombre == RolesSiga.AdministradorGeneral, ct);
    public void AgregarUsuario(Usuario u) => db.Usuarios.Add(u);
    public void AgregarRol(Rol r) => db.Roles.Add(r);
    public void AgregarAsignacion(UsuarioRol a) => db.UsuariosRoles.Add(a);
    public async Task GuardarAsync(CancellationToken ct) => await Resolver(() => db.SaveChangesAsync(ct));
    private static async Task<T> Resolver<T>(Func<Task<T>> accion)
    {
        try { return await accion(); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(e); }
    }
    private sealed class Transaccion(IDbContextTransaction real) : ITransaccionAcceso
    {
        public async Task ConfirmarAsync(CancellationToken ct) => await Resolver(async () => { await real.CommitAsync(ct); return true; });
        public ValueTask DisposeAsync() => real.DisposeAsync();
    }
}

