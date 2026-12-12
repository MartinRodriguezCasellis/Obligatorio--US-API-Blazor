using ApiObligatorio.Exceptions;
using ApiObligatorio.DTOs.Establecimiento;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class EstablecimientoService(
    IEstablecimientoRepository establecimientoRepository,
    IEmpresaRepository empresaRepository, IPermisosService permisos, IAuditoriaService auditoria) : IEstablecimientoService
{
    public async Task<IReadOnlyList<EstablecimientoDto>> ListarAsync(
        int empresaId, CancellationToken cancellationToken)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, cancellationToken);
        var establecimientos = await establecimientoRepository.ListarActivosPorEmpresaAsync(
            empresaId, cancellationToken);
        return establecimientos.Select(Mapear).ToList();
    }

    public async Task<EstablecimientoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, id, OperacionEmpresa.Leer, cancellationToken);
        var establecimiento = await establecimientoRepository.ObtenerPorIdAsync(id, cancellationToken);
        return establecimiento is null ? null : Mapear(establecimiento);
    }

    public async Task<EstablecimientoDto?> CrearAsync(
        CrearEstablecimientoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, dto.EmpresaId, OperacionEmpresa.Administrar, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(dto.EmpresaId, cancellationToken);
        if (empresa is null || !empresa.Activo)
        {
            return null;
        }

        var establecimiento = new Establecimiento
        {
            EmpresaId = dto.EmpresaId,
            Nombre = dto.Nombre,
            Ubicacion = dto.Ubicacion,
            Latitud = dto.Latitud,
            Longitud = dto.Longitud,
            SuperficieHa = dto.SuperficieHa,
            Activo = true
        };
        await establecimientoRepository.AgregarAsync(establecimiento, cancellationToken);

        var respuesta = Mapear(establecimiento);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Establecimiento", establecimiento.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(
        int id, ActualizarEstablecimientoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, id, OperacionEmpresa.Administrar, cancellationToken);
        var establecimiento = await establecimientoRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (establecimiento is null)
        {
            return false;
        }

        var antes = Mapear(establecimiento);
        establecimiento.Nombre = dto.Nombre;
        establecimiento.Ubicacion = dto.Ubicacion;
        establecimiento.Latitud = dto.Latitud;
        establecimiento.Longitud = dto.Longitud;
        establecimiento.SuperficieHa = dto.SuperficieHa;
        await establecimientoRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Establecimiento", establecimiento.Id, antes, Mapear(establecimiento), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, id, OperacionEmpresa.Administrar, cancellationToken);
        var establecimiento = await establecimientoRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (establecimiento is null)
        {
            return false;
        }

        var antes = Mapear(establecimiento);
        establecimiento.Activo = false;
        await establecimientoRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Establecimiento", establecimiento.Id, antes, Mapear(establecimiento), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private static EstablecimientoDto Mapear(Establecimiento establecimiento) => new(
        establecimiento.Id, establecimiento.EmpresaId, establecimiento.Nombre,
        establecimiento.Ubicacion, establecimiento.Latitud, establecimiento.Longitud,
        establecimiento.SuperficieHa, establecimiento.Activo);
}
