using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
namespace ApiObligatorio.Services;

public sealed class PermisosService(IPermisosRepository repository, IAccesoRepository accesos, IUsuarioActual actual) : IPermisosService
{
    public int UsuarioId => actual.Id;
    public async Task ExigirAutenticadoAsync(CancellationToken ct)
    {
        if (await accesos.PorIdAsync(actual.Id, ct) is not { Activo: true }) throw new IdentidadNoDisponibleException();
    }
    public async Task ExigirGeneralAsync(CancellationToken ct)
    {
        await ExigirAutenticadoAsync(ct);
        if (!await accesos.EsGeneralAsync(actual.Id, ct)) throw new AccesoDenegadoException();
    }
    public async Task ExigirEscrituraCatalogoAsync(CatalogoComun catalogo, int id, CancellationToken ct)
    {
        await ExigirGeneralAsync(ct);
        await repository.BloquearCatalogoAsync(catalogo, id, ct);
        await ExigirGeneralAsync(ct);
    }
    public async Task ExigirEmpresaAsync(int empresaId, OperacionEmpresa operacion, CancellationToken ct)
    {
        await ExigirAutenticadoAsync(ct);
        if (operacion != OperacionEmpresa.Leer) await accesos.BloquearEmpresaAsync(empresaId, ct);
        var ambito = await repository.ObtenerAmbitoAsync(RecursoEmpresa.Empresa, empresaId, ct);
        if (ambito is null) throw new RecursoNoDisponibleException();
        var general = await accesos.EsGeneralAsync(actual.Id, ct);
        var roles = await repository.RolesEmpresarialesAsync(actual.Id, empresaId, ct);
        if (!general && roles.Count == 0) throw new RecursoNoDisponibleException();
        if (operacion == OperacionEmpresa.Leer) return;
        if (!ambito.Activa && operacion != OperacionEmpresa.ModificarEmpresa) throw new AccesoDenegadoException();
        if (operacion == OperacionEmpresa.CargarFotografia)
        {
            if (!roles.Contains(RolesSiga.Operario)) throw new AccesoDenegadoException();
            return;
        }
        if (general || roles.Contains(RolesSiga.AdministradorEmpresa)) return;
        if (operacion is OperacionEmpresa.RegistrarEvento or OperacionEmpresa.RegistrarTarea or OperacionEmpresa.RegistrarEjecucion) return;
        if (operacion is OperacionEmpresa.Campanias or OperacionEmpresa.CorregirEvento or OperacionEmpresa.CorregirTarea or OperacionEmpresa.CorregirEjecucion && roles.Contains(RolesSiga.IngenieroAgronomo)) return;
        throw new AccesoDenegadoException();
    }
    public async Task<int> ExigirRecursoAsync(RecursoEmpresa recurso, int id, OperacionEmpresa operacion, CancellationToken ct)
    {
        if (recurso is RecursoEmpresa.Contratista or RecursoEmpresa.Insumo or RecursoEmpresa.Maquinaria && operacion != OperacionEmpresa.Leer)
        {
            var inicial = await repository.ObtenerAmbitoAsync(recurso, id, ct) ?? throw new RecursoNoDisponibleException();
            await ExigirEmpresaAsync(inicial.EmpresaId, operacion, ct);
            await repository.BloquearRecursoAsync(recurso, id, ct);
            var actual = await repository.ObtenerAmbitoAsync(recurso, id, ct) ?? throw new RecursoNoDisponibleException();
            if (actual.EmpresaId != inicial.EmpresaId) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
            await ExigirEmpresaAsync(actual.EmpresaId, operacion, ct);
            return actual.EmpresaId;
        }
        if (operacion != OperacionEmpresa.Leer) await repository.BloquearRecursoAsync(recurso, id, ct);
        var ambito = await repository.ObtenerAmbitoAsync(recurso, id, ct);
        if (ambito is null) throw new RecursoNoDisponibleException();
        await ExigirEmpresaAsync(ambito.EmpresaId, operacion, ct);
        return ambito.EmpresaId;
    }
    public async Task<IReadOnlyList<Empresa>> ListarEmpresasVisiblesAsync(CancellationToken ct)
    {
        await ExigirAutenticadoAsync(ct);
        return await repository.ListarEmpresasVisiblesAsync(actual.Id, ct);
    }
    public Task<ITransaccionAcceso> IniciarEscrituraAsync(CancellationToken ct) => accesos.IniciarTransaccionAsync(ct);
}
