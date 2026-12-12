using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;

public enum RecursoEmpresa { Empresa, Establecimiento, Potrero, Contratista, Insumo, Maquinaria, Campania, Evento, Tarea, Ejecucion, Evaluacion, Fotografia }
public enum OperacionEmpresa { Leer, Administrar, Campanias, ModificarEmpresa, RegistrarEvento, CorregirEvento, RegistrarTarea, CorregirTarea, RegistrarEjecucion, CorregirEjecucion, CargarFotografia }
public enum CatalogoComun { Cultivo, TipoEvento, TipoTarea }
public sealed record AmbitoEmpresa(int EmpresaId, bool Activa);

public interface IPermisosRepository
{
    Task<AmbitoEmpresa?> ObtenerAmbitoAsync(RecursoEmpresa recurso, int id, CancellationToken ct);
    Task<IReadOnlyList<string>> RolesEmpresarialesAsync(int usuarioId, int empresaId, CancellationToken ct);
    Task<IReadOnlyList<Empresa>> ListarEmpresasVisiblesAsync(int usuarioId, CancellationToken ct);
    Task BloquearRecursoAsync(RecursoEmpresa recurso, int id, CancellationToken ct);
    Task BloquearCatalogoAsync(CatalogoComun catalogo, int id, CancellationToken ct);
}

public interface IPermisosService
{
    int UsuarioId { get; }
    Task ExigirAutenticadoAsync(CancellationToken ct);
    Task ExigirGeneralAsync(CancellationToken ct);
    Task ExigirEscrituraCatalogoAsync(CatalogoComun catalogo, int id, CancellationToken ct);
    Task ExigirEmpresaAsync(int empresaId, OperacionEmpresa operacion, CancellationToken ct);
    Task<int> ExigirRecursoAsync(RecursoEmpresa recurso, int id, OperacionEmpresa operacion, CancellationToken ct);
    Task<IReadOnlyList<Empresa>> ListarEmpresasVisiblesAsync(CancellationToken ct);
    Task<ITransaccionAcceso> IniciarEscrituraAsync(CancellationToken ct);
}
