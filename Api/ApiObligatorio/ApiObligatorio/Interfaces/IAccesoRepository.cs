using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface ITransaccionAcceso : IAsyncDisposable { Task ConfirmarAsync(CancellationToken ct); }
public interface IAccesoRepository
{
    Task<ITransaccionAcceso> IniciarTransaccionAsync(CancellationToken ct);
    Task<Usuario?> PorEmailAsync(string email, CancellationToken ct);
    Task<Usuario?> PorIdAsync(int id, CancellationToken ct);
    Task<Usuario?> BloquearUsuarioAsync(int id, CancellationToken ct);
    Task<Empresa?> BloquearEmpresaAsync(int id, CancellationToken ct);
    Task<Rol?> BloquearRolAsync(int id, CancellationToken ct);
    Task<Rol?> RolPorIdAsync(int id, CancellationToken ct);
    Task<Rol?> RolPorNombreAsync(string nombre, CancellationToken ct);
    Task<IReadOnlyList<Rol>> RolesAsync(CancellationToken ct);
    Task<bool> PuedeAdministrarAsync(int actorId, int empresaId, CancellationToken ct);
    Task<bool> EsGeneralAsync(int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<Empresa>> EmpresasActivasAsync(CancellationToken ct);
    Task<IReadOnlyList<UsuarioRol>> AsignacionesAsync(int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<UsuarioRol>> MiembrosAsync(int empresaId, CancellationToken ct);
    Task<UsuarioRol?> AsignacionAsync(int empresaId, int usuarioId, int rolId, CancellationToken ct);
    Task<int> AdministradoresVigentesAsync(int empresaId, CancellationToken ct);
    Task<bool> GeneralInicializadoAsync(CancellationToken ct);
    void AgregarUsuario(Usuario usuario);
    void AgregarRol(Rol rol);
    void AgregarAsignacion(UsuarioRol asignacion);
    Task GuardarAsync(CancellationToken ct);
}

