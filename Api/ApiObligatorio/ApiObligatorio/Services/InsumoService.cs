using ApiObligatorio.DTOs.Insumo;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class InsumoService(IInsumoRepository repository, IEmpresaRepository empresaRepository, IPermisosService permisos, IAuditoriaService auditoria) : IInsumoService
{
    private const string ClaveDuplicada = "Ya existe un insumo con ese nombre y unidad de medida en la empresa.";

    public async Task<IReadOnlyList<InsumoDto>> ListarAsync(int empresaId, CancellationToken cancellationToken)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, cancellationToken);
        return (await repository.ListarActivosPorEmpresaAsync(empresaId, cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<InsumoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Insumo, id, OperacionEmpresa.Leer, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<InsumoDto?> CrearAsync(CrearInsumoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Empresa, dto.EmpresaId, OperacionEmpresa.Administrar, cancellationToken);
        var empresa = await empresaRepository.ObtenerPorIdAsync(dto.EmpresaId, cancellationToken);
        if (empresa is null || !empresa.Activo) return null;
        await ValidarClaveAsync(dto.EmpresaId, dto.Nombre, dto.UnidadMedida, null, cancellationToken);
        var entidad = new Insumo
        {
            EmpresaId = dto.EmpresaId,
            Nombre = dto.Nombre,
            UnidadMedida = dto.UnidadMedida,
            Activo = true
        };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Insumo", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarInsumoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Insumo, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        if (!string.Equals(entidad.UnidadMedida, dto.UnidadMedida, StringComparison.Ordinal) &&
            await repository.TieneUsosAsync(id, cancellationToken))
            throw new ConflictoCatalogoException("No se puede cambiar la unidad de un insumo ya utilizado; registre otro insumo.");
        await ValidarClaveAsync(entidad.EmpresaId, dto.Nombre, dto.UnidadMedida, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Nombre = dto.Nombre;
        entidad.UnidadMedida = dto.UnidadMedida;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Insumo", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Insumo, id, OperacionEmpresa.Administrar, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Insumo", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private async Task ValidarClaveAsync(int empresaId, string nombre, string unidadMedida, int? exceptoId, CancellationToken cancellationToken)
    {
        if (await repository.ExisteClaveAsync(empresaId, nombre, unidadMedida, exceptoId, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
    }

    private static InsumoDto Mapear(Insumo entidad) =>
        new(entidad.Id, entidad.EmpresaId, entidad.Nombre, entidad.UnidadMedida, entidad.Activo);
}
