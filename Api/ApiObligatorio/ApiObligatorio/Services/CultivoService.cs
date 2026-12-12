using ApiObligatorio.DTOs.Cultivo;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class CultivoService(ICultivoRepository repository, IPermisosService permisos, IAuditoriaService auditoria) : ICultivoService
{
    private const string NombreDuplicado = "Ya existe un cultivo con ese nombre.";
    private const string ClaveDuplicada = "Ya existe un cultivo con ese nombre.";

    public async Task<IReadOnlyList<CultivoDto>> ListarAsync(CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        return (await repository.ListarActivosAsync(cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<CultivoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<CultivoDto> CrearAsync(CrearCultivoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirGeneralAsync(cancellationToken);
        await ValidarNombreAsync(dto.Nombre, null, cancellationToken);
        var entidad = new Cultivo { Nombre = dto.Nombre, Activo = true };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "Cultivo", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarCultivoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.Cultivo, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        await ValidarNombreAsync(dto.Nombre, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Nombre = dto.Nombre;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "Cultivo", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.Cultivo, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "Cultivo", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private async Task ValidarNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken)
    {
        if (await repository.ExisteNombreAsync(nombre, exceptoId, cancellationToken))
            throw new ConflictoCatalogoException(NombreDuplicado);
    }

    private static CultivoDto Mapear(Cultivo entidad) =>
        new(entidad.Id, entidad.Nombre, entidad.Activo);
}
