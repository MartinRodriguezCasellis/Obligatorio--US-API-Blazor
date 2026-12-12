using ApiObligatorio.DTOs.TipoTarea;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class TipoTareaService(ITipoTareaRepository repository, IPermisosService permisos, IAuditoriaService auditoria) : ITipoTareaService
{
    private const string NombreDuplicado = "Ya existe un tipo de tarea con ese nombre.";
    private const string ClaveDuplicada = "Ya existe un tipo de tarea con ese código o nombre.";

    public async Task<IReadOnlyList<TipoTareaDto>> ListarAsync(CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        return (await repository.ListarActivosAsync(cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<TipoTareaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirAutenticadoAsync(cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<TipoTareaDto> CrearAsync(CrearTipoTareaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirGeneralAsync(cancellationToken);
        if (await repository.ExisteCodigoAsync(dto.Codigo, cancellationToken))
            throw new ConflictoCatalogoException("Ya existe un tipo de tarea con ese código.");
        await ValidarNombreAsync(dto.Nombre, null, cancellationToken);
        var entidad = new TipoTarea { Codigo = dto.Codigo, Nombre = dto.Nombre, Activo = true };
        if (!await repository.AgregarAsync(entidad, cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        var respuesta = Mapear(entidad);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoTarea", entidad.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarTipoTareaDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.TipoTarea, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        await ValidarNombreAsync(dto.Nombre, id, cancellationToken);
        var antes = Mapear(entidad);
        entidad.Nombre = dto.Nombre;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoTarea", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        await permisos.ExigirEscrituraCatalogoAsync(CatalogoComun.TipoTarea, id, cancellationToken);
        var entidad = await repository.ObtenerPorIdAsync(id, cancellationToken);
        if (entidad is null) return false;
        var antes = Mapear(entidad);
        entidad.Activo = false;
        if (!await repository.GuardarCambiosAsync(cancellationToken))
            throw new ConflictoCatalogoException(ClaveDuplicada);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, null, "TipoTarea", entidad.Id, antes, Mapear(entidad), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private async Task ValidarNombreAsync(string nombre, int? exceptoId, CancellationToken cancellationToken)
    {
        if (await repository.ExisteNombreAsync(nombre, exceptoId, cancellationToken))
            throw new ConflictoCatalogoException(NombreDuplicado);
    }

    private static TipoTareaDto Mapear(TipoTarea entidad) =>
        new(entidad.Id, entidad.Codigo, entidad.Nombre, entidad.Activo);
}
