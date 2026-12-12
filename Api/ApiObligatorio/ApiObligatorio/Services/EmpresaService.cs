using ApiObligatorio.Exceptions;
using ApiObligatorio.DTOs.Empresa;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class EmpresaService(IEmpresaRepository empresaRepository, IPermisosService permisos, IAuditoriaService auditoria) : IEmpresaService
{
    public async Task<IReadOnlyList<EmpresaDto>> ListarAsync(CancellationToken cancellationToken)
    {
        var empresas = await permisos.ListarEmpresasVisiblesAsync(cancellationToken);
        return empresas.Select(Mapear).ToList();
    }

    public async Task<EmpresaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, id, OperacionEmpresa.Leer, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(id, cancellationToken);
        return empresa is null ? null : Mapear(empresa);
    }

    public async Task<EmpresaDto> CrearAsync(CrearEmpresaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirGeneralAsync(cancellationToken);
        var empresa = new Empresa { Nombre = dto.Nombre, Activo = true };
        await empresaRepository.AgregarAsync(empresa, cancellationToken);

        var respuesta = Mapear(empresa);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa.Id, "Empresa", empresa.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(
        int id, ActualizarEmpresaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, id, OperacionEmpresa.ModificarEmpresa, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (empresa is null)
        {
            return false;
        }

        var antes = Mapear(empresa);
        empresa.Nombre = dto.Nombre;
        await empresaRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa.Id, "Empresa", empresa.Id, antes, Mapear(empresa), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, id, OperacionEmpresa.Leer, cancellationToken);
        await permisos.ExigirGeneralAsync(cancellationToken);
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, id, OperacionEmpresa.ModificarEmpresa, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (empresa is null)
        {
            return false;
        }

        var antes = Mapear(empresa);
        empresa.Activo = false;
        await empresaRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa.Id, "Empresa", empresa.Id, antes, Mapear(empresa), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private static EmpresaDto Mapear(Empresa empresa) => new(empresa.Id, empresa.Nombre, empresa.Activo);
}
