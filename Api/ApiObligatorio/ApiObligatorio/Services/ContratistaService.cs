using ApiObligatorio.DTOs.Contratista;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class ContratistaService(IContratistaRepository repository, IEmpresaRepository empresaRepository, IPermisosService permisos, IAuditoriaService auditoria) : IContratistaService
{
    private const string ClaveDuplicada = "Ya existe un contratista con ese documento o RUT en la empresa.";

    public async Task<IReadOnlyList<ContratistaDto>> ListarAsync(int empresaId, CancellationToken cancellationToken)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, cancellationToken);
        return (await repository.ListarActivosPorEmpresaAsync(empresaId, cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<ContratistaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Contratista, id, OperacionEmpresa.Leer, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<ContratistaDto?> CrearAsync(CrearContratistaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, dto.EmpresaId, OperacionEmpresa.Administrar, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(dto.EmpresaId, cancellationToken);
        if (empresa is null || !empresa.Activo) return null;
        var identificacion = NormalizarIdentificacion(dto.DocumentoORut);
        await ValidarClaveAsync(dto.EmpresaId, identificacion, null, cancellationToken);
        var entidad = new Contratista
        {
            EmpresaId = dto.EmpresaId,
            NombreORazonSocial = dto.NombreORazonSocial,
            DocumentoORut = identificacion,
            Telefono = dto.Telefono,
            Activo = true
        };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Contratista", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarContratistaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Contratista, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var identificacion = NormalizarIdentificacion(dto.DocumentoORut);
        await ValidarClaveAsync(entidad.EmpresaId, identificacion, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.NombreORazonSocial = dto.NombreORazonSocial;
        entidad.DocumentoORut = identificacion;
        entidad.Telefono = dto.Telefono;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Contratista", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Contratista, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Contratista", entidad.Id, antes, Mapear(entidad), cancellationToken);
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

    private static ContratistaDto Mapear(Contratista entidad) =>
        new(entidad.Id, entidad.EmpresaId, entidad.NombreORazonSocial, entidad.DocumentoORut, entidad.Telefono, entidad.Activo);
}
