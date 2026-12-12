using ApiObligatorio.DTOs.Maquinaria;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class MaquinariaService(IMaquinariaRepository repository, IEmpresaRepository empresaRepository, IPermisosService permisos, IAuditoriaService auditoria) : IMaquinariaService
{
    private const string ClaveDuplicada = "Ya existe una maquinaria con esa identificación en la empresa.";

    public async Task<IReadOnlyList<MaquinariaDto>> ListarAsync(int empresaId, CancellationToken cancellationToken)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, cancellationToken);
        return (await repository.ListarActivosPorEmpresaAsync(empresaId, cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<MaquinariaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Maquinaria, id, OperacionEmpresa.Leer, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<MaquinariaDto?> CrearAsync(CrearMaquinariaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, dto.EmpresaId, OperacionEmpresa.Administrar, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(dto.EmpresaId, cancellationToken);
        if (empresa is null || !empresa.Activo) return null;
        var identificacion = NormalizarIdentificacion(dto.Identificacion);
        await ValidarClaveAsync(dto.EmpresaId, identificacion, null, cancellationToken);
        var entidad = new Maquinaria
        {
            EmpresaId = dto.EmpresaId,
            Nombre = dto.Nombre,
            Identificacion = identificacion,
            Activo = true
        };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Maquinaria", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarMaquinariaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Maquinaria, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var identificacion = NormalizarIdentificacion(dto.Identificacion);
        await ValidarClaveAsync(entidad.EmpresaId, identificacion, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Nombre = dto.Nombre;
        entidad.Identificacion = identificacion;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Maquinaria", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Maquinaria, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Maquinaria", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private async Task ValidarClaveAsync(int empresaId, string? identificacion, int? exceptoId, CancellationToken cancellationToken)
    {
        if (identificacion is null) return;
        if (await repository.ExisteClaveAsync(empresaId, identificacion, exceptoId, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
    }

    private static string? NormalizarIdentificacion(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static MaquinariaDto Mapear(Maquinaria entidad) =>
        new(entidad.Id, entidad.EmpresaId, entidad.Nombre, entidad.Identificacion, entidad.Activo);
}
