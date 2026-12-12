using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using ApiObligatorio.Exceptions;
namespace ApiObligatorio.Repositories;

public sealed class PermisosRepository(SigaDbContext db) : IPermisosRepository
{
    public Task<AmbitoEmpresa?> ObtenerAmbitoAsync(RecursoEmpresa recurso, int id, CancellationToken ct) => recurso switch
    {
        RecursoEmpresa.Empresa => db.Empresas.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Id, e.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Establecimiento => db.Establecimientos.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.EmpresaId, e.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Potrero => db.Potreros.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Establecimiento.EmpresaId, e.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Contratista => db.Contratistas.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.EmpresaId, e.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Insumo => db.Insumos.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.EmpresaId, e.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Maquinaria => db.Maquinarias.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.EmpresaId, e.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Campania => db.Campanias.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Potrero.Establecimiento.EmpresaId, e.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Evento => db.Eventos.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Campania.Potrero.Establecimiento.EmpresaId, e.Campania.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Tarea => db.Tareas.Where(t => t.Id == id).Select(t => new AmbitoEmpresa(t.Campania.Potrero.Establecimiento.EmpresaId, t.Campania.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Ejecucion => db.EjecucionesTarea.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Tarea.Campania.Potrero.Establecimiento.EmpresaId, e.Tarea.Campania.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Evaluacion => db.EvaluacionesTarea.Where(e => e.Id == id).Select(e => new AmbitoEmpresa(e.Tarea.Campania.Potrero.Establecimiento.EmpresaId, e.Tarea.Campania.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        RecursoEmpresa.Fotografia => db.Fotografias.Where(f => f.Id == id).Select(f => new AmbitoEmpresa(
            f.EventoId.HasValue ? f.Evento!.Campania.Potrero.Establecimiento.EmpresaId : f.EjecucionTarea!.Tarea.Campania.Potrero.Establecimiento.EmpresaId,
            f.EventoId.HasValue ? f.Evento!.Campania.Potrero.Establecimiento.Empresa.Activo : f.EjecucionTarea!.Tarea.Campania.Potrero.Establecimiento.Empresa.Activo)).SingleOrDefaultAsync(ct),
        _ => throw new ArgumentOutOfRangeException(nameof(recurso))
    };

    public async Task<IReadOnlyList<string>> RolesEmpresarialesAsync(int usuarioId, int empresaId, CancellationToken ct) =>
        await db.UsuariosRoles.Where(a => a.UsuarioId == usuarioId && a.EmpresaId == empresaId && a.Activo && a.Usuario.Activo &&
            a.Empresa!.Activo && a.Rol.Activo && a.Rol.Ambito == "Empresa" &&
            (a.Rol.Nombre == RolesSiga.AdministradorEmpresa || a.Rol.Nombre == RolesSiga.IngenieroAgronomo || a.Rol.Nombre == RolesSiga.Operario))
            .Select(a => a.Rol.Nombre).ToListAsync(ct);

    public async Task<IReadOnlyList<Empresa>> ListarEmpresasVisiblesAsync(int usuarioId, CancellationToken ct) =>
        await db.Empresas.AsNoTracking().Where(e => e.Activo && db.UsuariosRoles.Any(a =>
            a.UsuarioId == usuarioId && a.Usuario.Activo && a.Activo && a.Rol.Activo && (
                (a.Rol.Nombre == RolesSiga.AdministradorGeneral && a.Rol.Ambito == "Plataforma" && a.EmpresaId == null) ||
                (a.EmpresaId == e.Id && a.Rol.Ambito == "Empresa" &&
                    (a.Rol.Nombre == RolesSiga.AdministradorEmpresa || a.Rol.Nombre == RolesSiga.IngenieroAgronomo || a.Rol.Nombre == RolesSiga.Operario)))))
            .OrderBy(e => e.Id).ToListAsync(ct);

    public async Task BloquearRecursoAsync(RecursoEmpresa recurso, int id, CancellationToken ct)
    {
        FormattableString consulta = recurso switch
        {
            RecursoEmpresa.Empresa => $"SELECT Id AS Value FROM Empresa WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Establecimiento => $"SELECT Id AS Value FROM Establecimiento WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Potrero => $"SELECT Id AS Value FROM Potrero WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Contratista => $"SELECT Id AS Value FROM Contratista WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Insumo => $"SELECT Id AS Value FROM Insumo WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Maquinaria => $"SELECT Id AS Value FROM Maquinaria WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Campania => $"SELECT Id AS Value FROM Campania WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Evento => $"SELECT Id AS Value FROM Evento WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Tarea => $"SELECT Id AS Value FROM Tarea WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Ejecucion => $"SELECT Id AS Value FROM EjecucionTarea WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Evaluacion => $"SELECT Id AS Value FROM EvaluacionTarea WHERE Id = {id} FOR UPDATE",
            RecursoEmpresa.Fotografia => $"SELECT Id AS Value FROM Fotografia WHERE Id = {id} FOR UPDATE",
            _ => throw new ArgumentOutOfRangeException(nameof(recurso))
        };
        try
        {
            await db.Database.SqlQuery<int>(consulta).ToListAsync(ct);
        }
        catch (MySqlException error) when (error.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(error); }
    }
    public async Task BloquearCatalogoAsync(CatalogoComun catalogo, int id, CancellationToken ct)
    {
        FormattableString consulta = catalogo switch
        {
            CatalogoComun.Cultivo => $"SELECT Id AS Value FROM Cultivo WHERE Id = {id} FOR UPDATE",
            CatalogoComun.TipoEvento => $"SELECT Id AS Value FROM TipoEvento WHERE Id = {id} FOR UPDATE",
            CatalogoComun.TipoTarea => $"SELECT Id AS Value FROM TipoTarea WHERE Id = {id} FOR UPDATE",
            _ => throw new ArgumentOutOfRangeException(nameof(catalogo))
        };
        try { await db.Database.SqlQuery<int>(consulta).ToListAsync(ct); }
        catch (MySqlException error) when (error.Number is 1062 or 1205 or 1213)
        { throw new ConflictoPersistenciaAccesoException(error); }
    }
}
