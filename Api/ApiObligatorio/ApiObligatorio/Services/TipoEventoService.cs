using ApiObligatorio.DTOs.TipoEvento;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class TipoEventoService(ITipoEventoRepository repository, IPermisosService permisos, IAuditoriaService auditoria) : ITipoEventoService
{
    private const string ClaveDuplicada = "Ya existe un tipo de evento con ese nombre en la categoría.";

    public async Task<IReadOnlyList<TipoEventoDto>> ListarAsync(CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        return (await repository.ListarActivosAsync(cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<TipoEventoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<TipoEventoDto> CrearAsync(CrearTipoEventoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirGeneralAsync(cancellationToken);
        await ValidarClaveAsync(dto.Categoria, dto.Nombre, null, cancellationToken);
        var entidad = new TipoEvento { Nombre = dto.Nombre, Categoria = dto.Categoria, Activo = true };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoEvento", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarTipoEventoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.TipoEvento, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        await ValidarClaveAsync(entidad.Categoria, dto.Nombre, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Nombre = dto.Nombre;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoEvento", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CorregirCategoriaAsync(
        int id, CorregirCategoriaTipoEventoDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.TipoEvento, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        if (await repository.TieneEventosAsync(id, cancellationToken))
            throw new ConflictoCatalogoException("No se puede corregir la categoría de un tipo de evento que ya fue utilizado.");

        await ValidarClaveAsync(dto.Categoria, entidad.Nombre, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Categoria = dto.Categoria;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoEvento", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.TipoEvento, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoEvento", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private async Task ValidarClaveAsync(string categoria, string nombre, int? exceptoId, CancellationToken cancellationToken)
    {
        if (await repository.ExisteNombreEnCategoriaAsync(categoria, nombre, exceptoId, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
    }

    private static TipoEventoDto Mapear(TipoEvento entidad) => new(entidad.Id, entidad.Nombre, entidad.Categoria, entidad.Activo);
}
