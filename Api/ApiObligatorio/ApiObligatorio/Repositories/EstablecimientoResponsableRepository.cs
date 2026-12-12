using ApiObligatorio.Data;
using ApiObligatorio.DTOs.Responsable;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class EstablecimientoResponsableRepository(SigaDbContext db, IAccesoRepository accesos) : IEstablecimientoResponsableRepository
{
    private IQueryable<Usuario> UsuariosElegibles(int empresaId) => db.Usuarios.AsNoTracking().Where(u =>
        u.Activo && db.Empresas.Any(e => e.Id == empresaId && e.Activo) &&
        db.UsuariosRoles.Any(a => a.UsuarioId == u.Id && a.Activo && a.Rol.Activo && (
            (a.EmpresaId == null && a.Rol.Ambito == "Plataforma" && a.Rol.Nombre == RolesSiga.AdministradorGeneral) ||
            (a.EmpresaId == empresaId && a.Rol.Ambito == "Empresa" &&
                (a.Rol.Nombre == RolesSiga.AdministradorEmpresa || a.Rol.Nombre == RolesSiga.IngenieroAgronomo || a.Rol.Nombre == RolesSiga.Operario)))));

    private IQueryable<ResponsableDto> Consulta(int establecimientoId, int empresaId, int? usuarioId = null)
    {
        var elegibles = UsuariosElegibles(empresaId);
        return db.EstablecimientosResponsables.AsNoTracking().Where(r => r.EstablecimientoId == establecimientoId && (!usuarioId.HasValue || r.UsuarioId == usuarioId.Value))
            .OrderBy(r => r.Usuario.NombreCompleto).ThenBy(r => r.UsuarioId)
            .Select(r => new ResponsableDto(r.UsuarioId, r.Usuario.NombreCompleto, r.Activo, elegibles.Any(u => u.Id == r.UsuarioId)));
    }
    public Task<Establecimiento?> ObtenerEstablecimientoAsync(int id, CancellationToken ct) =>
        db.Establecimientos.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, ct);
    public async Task<IReadOnlyList<ResponsableDto>> ListarAsync(int establecimientoId, int empresaId, CancellationToken ct) =>
        await Consulta(establecimientoId, empresaId).ToListAsync(ct);
    public Task<ResponsableDto> ConsultarAsync(int establecimientoId, int empresaId, int usuarioId, CancellationToken ct) =>
        Consulta(establecimientoId, empresaId, usuarioId).SingleAsync(ct);
    public async Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int empresaId, CancellationToken ct) =>
        await UsuariosElegibles(empresaId).OrderBy(u => u.NombreCompleto).ThenBy(u => u.Id)
            .Select(u => new ResponsableDisponibleDto(u.Id, u.NombreCompleto)).ToListAsync(ct);
    public Task<bool> EsElegibleAsync(int empresaId, int usuarioId, CancellationToken ct) =>
        UsuariosElegibles(empresaId).AnyAsync(u => u.Id == usuarioId, ct);
    public async Task<bool> BloquearUsuarioAsync(int usuarioId, CancellationToken ct) =>
        await accesos.BloquearUsuarioAsync(usuarioId, ct) is not null;
    public Task<EstablecimientoResponsable?> ObtenerAsignacionAsync(int establecimientoId, int usuarioId, CancellationToken ct) =>
        db.EstablecimientosResponsables.SingleOrDefaultAsync(r => r.EstablecimientoId == establecimientoId && r.UsuarioId == usuarioId, ct);
    public void Agregar(EstablecimientoResponsable responsable) => db.EstablecimientosResponsables.Add(responsable);
    public async Task GuardarAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(e); }
    }
}
