using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Responsable;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class EstablecimientoResponsableService(IEstablecimientoResponsableRepository repository,
    IPermisosService permisos, IAuditoriaService auditoria) : IEstablecimientoResponsableService
{
    public async Task<IReadOnlyList<ResponsableDto>> ListarAsync(int establecimientoId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, establecimientoId, OperacionEmpresa.Leer, ct);
        return await repository.ListarAsync(establecimientoId, empresa, ct);
    }
    public async Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int establecimientoId, CancellationToken ct)
    {
        var empresa = await ExigirAdministracionAsync(establecimientoId, ct);
        var establecimiento = await repository.ObtenerEstablecimientoAsync(establecimientoId, ct) ?? throw new RecursoNoDisponibleException();
        return establecimiento.Activo ? await repository.ListarDisponiblesAsync(empresa, ct) : [];
    }
    public async Task<AsignacionResponsableDto> AsignarAsync(int establecimientoId, AsignarResponsableDto dto, CancellationToken ct)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(ct);
        var empresa = await ExigirAdministracionAsync(establecimientoId, ct);
        var establecimiento = await repository.ObtenerEstablecimientoAsync(establecimientoId, ct) ?? throw new RecursoNoDisponibleException();
        if (!establecimiento.Activo) throw new ConflictoAccesoException("El establecimiento debe estar activo para asignar o reactivar responsables.");
        if (!await repository.BloquearUsuarioAsync(dto.UsuarioId, ct)) throw new RecursoNoDisponibleException();
        if (!await repository.EsElegibleAsync(empresa, dto.UsuarioId, ct))
            throw new ValidationException(new ValidationResult("El usuario no tiene acceso vigente a la empresa.", [nameof(dto.UsuarioId)]), null, null);
        await ExigirAdministracionAsync(establecimientoId, ct);
        var asignacion = await repository.ObtenerAsignacionAsync(establecimientoId, dto.UsuarioId, ct);
        ResponsableDto? antes = asignacion is null ? null : await repository.ConsultarAsync(establecimientoId, empresa, dto.UsuarioId, ct);
        var resultado = asignacion is null ? "Creada" : asignacion.Activo ? "YaActiva" : "Reactivada";
        if (resultado != "YaActiva")
        {
            if (asignacion is null)
            {
                asignacion = new EstablecimientoResponsable { EstablecimientoId = establecimientoId, UsuarioId = dto.UsuarioId };
                repository.Agregar(asignacion);
            }
            else asignacion.Activo = true;
            await repository.GuardarAsync(ct);
            var despues = await repository.ConsultarAsync(establecimientoId, empresa, dto.UsuarioId, ct);
            await auditoria.CambioResponsableAsync(permisos.UsuarioId, empresa, establecimientoId, antes, despues, ct);
        }
        await transaccion.ConfirmarAsync(ct);
        var dato = await repository.ConsultarAsync(establecimientoId, empresa, dto.UsuarioId, ct);
        return new(dato.UsuarioId, dato.NombreCompleto, dato.Activo, dato.AccesoVigente, resultado);
    }
    public async Task RetirarAsync(int establecimientoId, int usuarioId, CancellationToken ct)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(ct);
        var empresa = await ExigirAdministracionAsync(establecimientoId, ct);
        var asignacion = await repository.ObtenerAsignacionAsync(establecimientoId, usuarioId, ct) ?? throw new RecursoNoDisponibleException();
        if (asignacion.Activo)
        {
            var antes = await repository.ConsultarAsync(establecimientoId, empresa, usuarioId, ct);
            asignacion.Activo = false;
            await repository.GuardarAsync(ct);
            var despues = await repository.ConsultarAsync(establecimientoId, empresa, usuarioId, ct);
            await auditoria.CambioResponsableAsync(permisos.UsuarioId, empresa, establecimientoId, antes, despues, ct);
        }
        await transaccion.ConfirmarAsync(ct);
    }
    private async Task<int> ExigirAdministracionAsync(int establecimientoId, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, establecimientoId, OperacionEmpresa.Leer, ct);
        return await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, establecimientoId, OperacionEmpresa.Administrar, ct);
    }
}
