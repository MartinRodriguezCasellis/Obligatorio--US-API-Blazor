using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Campania;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;

namespace ApiObligatorio.Services;

public sealed class CampaniaService(ICampaniaRepository repository, IPermisosService permisos, IAuditoriaService auditoria) : ICampaniaService
{
    public async Task<CampaniaDto> CrearAsync(CrearCampaniaDto dto, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            await using var transaccion = await repository.IniciarTransaccionAsync(cancellationToken);
            await repository.BloquearPotreroAsync(dto.PotreroId, cancellationToken);
            var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Potrero, dto.PotreroId, OperacionEmpresa.Campanias, cancellationToken);
            await ValidarContextoAsync(dto.PotreroId, nameof(dto.PotreroId), cancellationToken);
            var ids = dto.CultivoIds!;
            await ValidarCultivosAsync(ids, nameof(dto.CultivoIds), cancellationToken);
            var anteriores = await repository.ListarValidasPorPotreroAsync(dto.PotreroId, cancellationToken);
            if (anteriores.Any(c => c.FechaFin is null))
                throw new ConflictoCampaniaException("Ya existe una campaña válida abierta en el potrero.");
            if (anteriores.Any(c => c.FechaFin > dto.FechaInicio))
                throw new ConflictoCampaniaException("La campaña se solapa con un período histórico válido del potrero.");

            var campania = new Campania
            {
                PotreroId = dto.PotreroId,
                FechaInicio = dto.FechaInicio!.Value,
                Activo = true,
                Cultivos = ids.Select(CrearCultivo).ToList()
            };
            repository.Agregar(campania);
            await repository.GuardarCambiosAsync(cancellationToken);
            var respuesta = Mapear(campania);
            await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Campania", campania.Id, null, respuesta, cancellationToken);
            foreach (var cultivo in campania.Cultivos)
                await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "CampaniaCultivo", cultivo.Id, null, Mapear(cultivo), cancellationToken);
            await transaccion.ConfirmarAsync(cancellationToken);
            return respuesta;
        }
        catch (ConflictoPersistenciaCampaniaException error)
        {
            throw ConflictoConcurrente(error);
        }
    }

    public async Task<IReadOnlyList<CampaniaDto>> ListarAsync(int empresaId, int? potreroId, CancellationToken cancellationToken)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, cancellationToken);
        if (potreroId.HasValue && await permisos.ExigirRecursoAsync(RecursoEmpresa.Potrero, potreroId.Value, OperacionEmpresa.Leer, cancellationToken) != empresaId)
            throw new RecursoNoDisponibleException();
        return (await repository.ListarPorEmpresaAsync(empresaId, potreroId, cancellationToken)).Select(Mapear).ToList();
    }

    public async Task<CampaniaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, id, OperacionEmpresa.Leer, cancellationToken);
        var campania = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return campania is null ? null : Mapear(campania);
    }

    public async Task<CampaniaCultivoDto?> AgregarCultivoAsync(int id, AgregarCultivoCampaniaDto dto, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            await using var transaccion = await repository.IniciarTransaccionAsync(cancellationToken);
            var campania = await repository.BloquearCampaniaAsync(id, cancellationToken);
            var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, id, OperacionEmpresa.Campanias, cancellationToken);
            if (campania is null) return null;
            if (!campania.Activo || campania.FechaFin is not null)
                throw new ConflictoCampaniaException("Solo se pueden agregar cultivos a una campaña activa y abierta.");
            if (!campania.Cultivos.Any(c => c.Activo && c.Estado == "EnCurso"))
                throw new ConflictoCampaniaException("Debe quedar al menos un cultivo válido EnCurso para agregar otro.");
            if (campania.Cultivos.Any(c => c.CultivoId == dto.CultivoId))
                throw new ConflictoCampaniaException("El cultivo ya fue registrado en esta campaña.");
            await ValidarContextoAsync(campania.PotreroId, nameof(CrearCampaniaDto.PotreroId), cancellationToken);
            await ValidarCultivosAsync([dto.CultivoId], nameof(dto.CultivoId), cancellationToken);
            var cultivo = CrearCultivo(dto.CultivoId);
            cultivo.CampaniaId = id;
            repository.AgregarCultivo(cultivo);
            await repository.GuardarCambiosAsync(cancellationToken);
            var respuesta = Mapear(cultivo);
            await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "CampaniaCultivo", cultivo.Id, null, respuesta, cancellationToken);
            await transaccion.ConfirmarAsync(cancellationToken);
            return respuesta;
        }
        catch (ConflictoPersistenciaCampaniaException error)
        {
            throw ConflictoConcurrente(error);
        }
    }

    private async Task ValidarContextoAsync(int potreroId, string campo, CancellationToken cancellationToken)
    {
        var potrero = await repository.ObtenerContextoPotreroAsync(potreroId, cancellationToken);
        if (potrero is null || !potrero.Activo || !potrero.Establecimiento.Activo || !potrero.Establecimiento.Empresa.Activo)
            throw Invalido("El potrero, su establecimiento y su empresa deben existir y estar activos.", campo);
    }

    private async Task ValidarCultivosAsync(IReadOnlyList<int> ids, string campo, CancellationToken cancellationToken)
    {
        if (ids.Count == 0 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Count)
            throw Invalido("Debe indicar cultivos positivos, sin repeticiones.", campo);
        var cultivos = await repository.ObtenerCultivosAsync(ids.ToArray(), cancellationToken);
        if (cultivos.Count != ids.Count || cultivos.Any(c => !c.Activo))
            throw Invalido("Todos los cultivos deben existir y estar activos.", campo);
    }

    private static CampaniaCultivo CrearCultivo(int cultivoId) =>
        new() { CultivoId = cultivoId, Estado = "EnCurso", FechaFin = null, Activo = true };

    private static ValidationException Invalido(string mensaje, string campo) =>
        new(new ValidationResult(mensaje, [campo]), null, null);

    private static ConflictoCampaniaException ConflictoConcurrente(Exception causa) =>
        new("La operación entró en conflicto con otra escritura. Vuelva a intentar.", causa);

    private static CampaniaDto Mapear(Campania c) =>
        new(c.Id, c.PotreroId, c.FechaInicio, c.FechaFin, c.Activo, c.Cultivos.OrderBy(cc => cc.Id).Select(Mapear).ToList());

    private static CampaniaCultivoDto Mapear(CampaniaCultivo c) =>
        new(c.Id, c.CampaniaId, c.CultivoId, c.Estado, c.FechaFin, c.Observaciones, c.Activo);
}

