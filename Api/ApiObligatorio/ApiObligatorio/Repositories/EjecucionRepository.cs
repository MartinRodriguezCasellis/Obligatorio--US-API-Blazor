using ApiObligatorio.Data;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;

public sealed class EjecucionRepository(SigaDbContext db, IAccesoRepository accesos) : IEjecucionRepository
{
    public Task<EjecucionTarea?> ObtenerAsync(int id, CancellationToken ct) => db.EjecucionesTarea.AsNoTracking().Include(e => e.Tarea).SingleOrDefaultAsync(e => e.Id == id, ct);
    public async Task<EjecucionTarea?> BloquearAsync(int id, CancellationToken ct) => await Resolver(async () =>
        (await db.EjecucionesTarea.FromSqlInterpolated($"SELECT * FROM `EjecucionTarea` WHERE `Id` = {id} FOR UPDATE").ToListAsync(ct)).SingleOrDefault());
    public async Task<IReadOnlyList<EjecucionTarea>> ListarAsync(int empresaId, int? tareaId, CancellationToken ct) =>
        await db.EjecucionesTarea.AsNoTracking().Include(e => e.Tarea).Where(e => e.Activo && e.Tarea.Campania.Potrero.Establecimiento.EmpresaId == empresaId &&
            (!tareaId.HasValue || e.TareaId == tareaId.Value)).OrderBy(e => e.Id).ToListAsync(ct);
    public Task<Usuario?> BloquearEjecutorAsync(int id, CancellationToken ct) => accesos.BloquearUsuarioAsync(id, ct);
    public Task<bool> TieneAccesoEjecutorAsync(int id, int empresaId, CancellationToken ct) =>
        AccesosEjecutor(empresaId).AnyAsync(a => a.UsuarioId == id, ct);
    public async Task<IReadOnlyList<Usuario>> ListarEjecutoresDisponiblesAsync(int empresaId, int? soloUsuarioId, CancellationToken ct) =>
        await AccesosEjecutor(empresaId)
            .Where(a => a.Usuario.Activo && (!soloUsuarioId.HasValue || a.UsuarioId == soloUsuarioId.Value))
            .Select(a => a.Usuario)
            .Distinct().OrderBy(u => u.NombreCompleto).ThenBy(u => u.Id).ToListAsync(ct);
    private IQueryable<UsuarioRol> AccesosEjecutor(int empresaId) => db.UsuariosRoles.AsNoTracking().Where(a =>
        a.Activo && a.Rol.Activo && (
            (a.Rol.Nombre == RolesSiga.AdministradorGeneral && a.Rol.Ambito == "Plataforma" && a.EmpresaId == null) ||
            (a.EmpresaId == empresaId && a.Empresa!.Activo && a.Rol.Ambito == "Empresa" &&
                (a.Rol.Nombre == RolesSiga.AdministradorEmpresa || a.Rol.Nombre == RolesSiga.IngenieroAgronomo || a.Rol.Nombre == RolesSiga.Operario))));
    public Task<bool> TieneEfectosPosterioresAsync(int id, CancellationToken ct) => db.Tareas.Where(t => t.Id == id).AnyAsync(t => t.Cosecha != null || t.Evaluaciones.Any(), ct);
    public Task<bool> TieneRecursosActivosAsync(int id, CancellationToken ct) => db.Tareas.Where(t => t.Id == id).AnyAsync(t => t.Insumos.Any(i => i.Activo) || t.Maquinarias.Any(m => m.Activo), ct);
    public Task<int> ContarActivasAsync(int id, CancellationToken ct) => db.EjecucionesTarea.CountAsync(e => e.TareaId == id && e.Activo, ct);
    public Task<EjecucionTarea?> ObtenerPorClaveAsync(int autorId, Guid clave, CancellationToken ct) =>
        db.EjecucionesTarea.AsNoTracking().Include(e => e.Tarea).SingleOrDefaultAsync(e => e.RegistradaPorId == autorId && e.ClaveCliente == clave, ct);
    public void Agregar(EjecucionTarea e) => db.EjecucionesTarea.Add(e);
    public async Task GuardarAsync(CancellationToken ct) => await Resolver(() => db.SaveChangesAsync(ct));
    private static async Task<T> Resolver<T>(Func<Task<T>> accion)
    {
        try { return await accion(); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 }) { throw new ConflictoPersistenciaAccesoException(e); }
        catch (MySqlException e) when (e.Number is 1062 or 1205 or 1213) { throw new ConflictoPersistenciaAccesoException(e); }
    }
}
