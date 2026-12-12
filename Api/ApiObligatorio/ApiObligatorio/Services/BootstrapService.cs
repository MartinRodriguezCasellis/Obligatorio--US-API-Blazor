using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Security;
using Microsoft.AspNetCore.Identity;
namespace ApiObligatorio.Services;
public sealed class BootstrapService(IAccesoRepository repository, IAuditoriaService auditoria,
    IPasswordHasher<Usuario> hasher, IConfiguration configuracion, IHostEnvironment environment) : IBootstrapService
{
    public async Task<bool> InicializarAsync(CancellationToken ct)
    {
        if ((!environment.IsDevelopment() && !environment.IsEnvironment("Testing")) ||
            !configuracion.GetValue<bool>("Bootstrap:Enabled"))
            throw new InvalidOperationException("Bootstrap está deshabilitado o el entorno no está permitido.");
        try
        {
            await using var tx = await repository.IniciarTransaccionAsync(ct);
            var general = await repository.RolPorNombreAsync(RolesSiga.AdministradorGeneral, ct);
            if (general is null)
            {
                general = new Rol { Nombre = RolesSiga.AdministradorGeneral, Ambito = "Plataforma" };
                repository.AgregarRol(general);
                await repository.GuardarAsync(ct);
            }
            await repository.BloquearRolAsync(general.Id, ct);
            if (general.Nombre != RolesSiga.AdministradorGeneral || general.Ambito != "Plataforma")
                throw new ConflictoAccesoException("Los roles existentes son incompatibles con el bootstrap.");
            if (await repository.GeneralInicializadoAsync(ct)) return false;
            if (!general.Activo) throw new ConflictoAccesoException("El rol global está inactivo.");
            var email = configuracion["Bootstrap:Email"];
            var nombre = configuracion["Bootstrap:NombreCompleto"];
            var password = configuracion["Bootstrap:Password"];
            if (!Credenciales.EmailValido(email)) throw new InvalidOperationException("Falta un email de bootstrap válido.");
            Credenciales.ValidarAlta(nombre, password);
            if (await repository.PorEmailAsync(Credenciales.NormalizarEmail(email!), ct) is not null)
                throw new ConflictoAccesoException("El email inicial ya existe; no se modifica ni se promueve esa cuenta.");
            foreach (var nombreRol in new[] { RolesSiga.AdministradorEmpresa, RolesSiga.IngenieroAgronomo, RolesSiga.Operario })
            {
                var rol = await repository.RolPorNombreAsync(nombreRol, ct);
                if (rol is null) repository.AgregarRol(new Rol { Nombre = nombreRol, Ambito = "Empresa" });
                else if (rol.Nombre != nombreRol || rol.Ambito != "Empresa" || !rol.Activo)
                    throw new ConflictoAccesoException("Los roles existentes son incompatibles con el bootstrap.");
            }
            var u = new Usuario { Email = Credenciales.NormalizarEmail(email!), NombreCompleto = nombre!, Activo = true };
            u.PasswordHash = hasher.HashPassword(u, password!);
            repository.AgregarUsuario(u);
            await repository.GuardarAsync(ct);
            var a = new UsuarioRol { UsuarioId = u.Id, RolId = general.Id, EmpresaId = null, Activo = true };
            repository.AgregarAsignacion(a);
            await repository.GuardarAsync(ct);
            await auditoria.AltaUsuarioAsync(u, u.Id, true, ct);
            await auditoria.AsignacionAsync(a, u.Id, null, true, ct);
            await tx.ConfirmarAsync(ct);
            return true;
        }
        catch (ConflictoPersistenciaAccesoException e)
        { throw new ConflictoAccesoException("La inicialización entró en conflicto con otra operación.", e); }
    }
}

