using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.RecursosTarea;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
namespace ApiObligatorio.Services;

public sealed class RecursosTareaService(IRecursosTareaRepository repository, ITareaRepository tareas, ICampaniaRepository campanias,
    IPermisosService permisos, IAuditoriaService auditoria) : IRecursosTareaService
{
    private const decimal MaxCantidad = 99999999999.999m;

    public async Task<IReadOnlyList<TareaInsumoDto>> ListarInsumosAsync(int tareaId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        return (await repository.ListarInsumosAsync(tareaId, empresa, ct)).Select(Mapear).ToList();
    }
    public async Task<TareaInsumoDto?> ObtenerInsumoAsync(int tareaId, int insumoId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        var uso = await repository.ObtenerUsoInsumoAsync(tareaId, insumoId, ct);
        return uso is null || uso.Insumo.EmpresaId != empresa ? null : Mapear(uso);
    }
    public async Task<IReadOnlyList<TareaMaquinariaDto>> ListarMaquinariasAsync(int tareaId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        return (await repository.ListarMaquinariasAsync(tareaId, empresa, ct)).Select(Mapear).ToList();
    }
    public async Task<TareaMaquinariaDto?> ObtenerMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct)
    {
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        var uso = await repository.ObtenerUsoMaquinariaAsync(tareaId, maquinariaId, ct);
        return uso is null || uso.Maquinaria.EmpresaId != empresa ? null : Mapear(uso);
    }
    public async Task<(bool Creado, TareaInsumoDto Dto)> EstablecerInsumoAsync(int tareaId, int insumoId, ActualizarTareaInsumoDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (_, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.CorregirTarea, true, ct);
        var uso = await repository.ObtenerUsoInsumoAsync(tareaId, insumoId, ct);
        var catalogo = await InsumoAsync(insumoId, empresa, uso is null || !uso.Activo, ct);
        var antes = uso is null ? null : Mapear(uso);
        if (uso is null) { uso = new() { TareaId = tareaId, InsumoId = insumoId, Insumo = catalogo }; repository.Agregar(uso); }
        uso.Cantidad = dto.CantidadTotal; uso.Activo = true;
        await repository.GuardarAsync(ct); var respuesta = Mapear(uso);
        await auditoria.CambioInsumoAsync(permisos.UsuarioId, empresa, antes, respuesta, ct);
        await tx.ConfirmarAsync(ct); return (antes is null, respuesta);
    }
    public async Task<(bool Creado, TareaMaquinariaDto Dto)> EstablecerMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (_, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.CorregirTarea, true, ct);
        var uso = await repository.ObtenerUsoMaquinariaAsync(tareaId, maquinariaId, ct);
        var catalogo = await MaquinariaAsync(maquinariaId, empresa, uso is null || !uso.Activo, ct);
        var antes = uso is null ? null : Mapear(uso);
        if (uso is null) { uso = new() { TareaId = tareaId, MaquinariaId = maquinariaId, Maquinaria = catalogo }; repository.Agregar(uso); }
        uso.Activo = true; await repository.GuardarAsync(ct); var respuesta = Mapear(uso);
        await auditoria.CambioMaquinariaAsync(permisos.UsuarioId, empresa, antes, respuesta, ct);
        await tx.ConfirmarAsync(ct); return (antes is null, respuesta);
    }
    public async Task InactivarInsumoAsync(int tareaId, int insumoId, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (_, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.CorregirTarea, true, ct);
        var uso = await repository.ObtenerUsoInsumoAsync(tareaId, insumoId, ct) ?? throw new RecursoNoDisponibleException();
        if (uso.Insumo.EmpresaId != empresa) throw new RecursoNoDisponibleException();
        if (!uso.Activo) throw new ConflictoAccesoException("El uso del insumo ya está inactivo.");
        var antes = Mapear(uso); uso.Activo = false; await repository.GuardarAsync(ct);
        await auditoria.CambioInsumoAsync(permisos.UsuarioId, empresa, antes, Mapear(uso), ct); await tx.ConfirmarAsync(ct);
    }
    public async Task InactivarMaquinariaAsync(int tareaId, int maquinariaId, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (_, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.CorregirTarea, true, ct);
        var uso = await repository.ObtenerUsoMaquinariaAsync(tareaId, maquinariaId, ct) ?? throw new RecursoNoDisponibleException();
        if (uso.Maquinaria.EmpresaId != empresa) throw new RecursoNoDisponibleException();
        if (!uso.Activo) throw new ConflictoAccesoException("El uso de maquinaria ya está inactivo.");
        var antes = Mapear(uso); uso.Activo = false; await repository.GuardarAsync(ct);
        await auditoria.CambioMaquinariaAsync(permisos.UsuarioId, empresa, antes, Mapear(uso), ct); await tx.ConfirmarAsync(ct);
    }
    public async Task EstablecerCostoAsync(int tareaId, ActualizarCostoTareaDto dto, CancellationToken ct)
    {
        await using var tx = await permisos.IniciarEscrituraAsync(ct);
        var (tarea, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.CorregirTarea, false, ct);
        var antes = TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen);
        tarea.CostoTotal = dto.CostoTotal; await tareas.GuardarAsync(ct);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresa, "Tarea", tarea.Id, antes, TareasPresentacion.Mapear(tarea, tarea.TipoTarea, tarea.EventoOrigen), ct);
        await tx.ConfirmarAsync(ct);
    }
    public async Task AcumularAsync(int tareaId, IReadOnlyList<InsumoUtilizadoDto?>? insumos, IReadOnlyList<int>? maquinarias, CancellationToken ct)
    {
        if ((insumos is null || insumos.Count == 0) && (maquinarias is null || maquinarias.Count == 0)) return;
        if (!repository.TieneTransaccion) throw new InvalidOperationException("La utilización requiere la transacción de alta de la jornada.");
        if (insumos is not null && (insumos.Any(i => i is null) || insumos.Select(i => i!.InsumoId).Distinct().Count() != insumos.Count))
            throw Invalido("No se admiten insumos nulos o repetidos en una carga.", "InsumosUtilizados");
        if (maquinarias is not null && (maquinarias.Any(id => id <= 0) || maquinarias.Distinct().Count() != maquinarias.Count))
            throw Invalido("Los identificadores de maquinaria deben ser positivos y no repetidos.", "MaquinariaUtilizadaIds");
        var (_, empresa) = await ContextoAsync(tareaId, OperacionEmpresa.RegistrarEjecucion, true, ct);
        foreach (var dato in (insumos ?? []).OrderBy(i => i!.InsumoId))
        {
            var catalogo = await InsumoAsync(dato!.InsumoId, empresa, true, ct);
            var uso = await repository.ObtenerUsoInsumoAsync(tareaId, dato.InsumoId, ct); var antes = uso is null ? null : Mapear(uso);
            var cantidad = (uso is { Activo: true } ? uso.Cantidad : 0m) + dato.Cantidad;
            if (cantidad > MaxCantidad) throw Invalido("El total acumulado excede decimal(14,3). Corrija el total antes de registrar más consumo.", "InsumosUtilizados");
            if (uso is null) { uso = new() { TareaId = tareaId, InsumoId = dato.InsumoId, Insumo = catalogo }; repository.Agregar(uso); }
            uso.Cantidad = cantidad; uso.Activo = true; await repository.GuardarAsync(ct);
            await auditoria.CambioInsumoAsync(permisos.UsuarioId, empresa, antes, Mapear(uso), ct);
        }
        foreach (var id in (maquinarias ?? []).Order())
        {
            var catalogo = await MaquinariaAsync(id, empresa, true, ct);
            var uso = await repository.ObtenerUsoMaquinariaAsync(tareaId, id, ct); var antes = uso is null ? null : Mapear(uso);
            if (uso is null) { uso = new() { TareaId = tareaId, MaquinariaId = id, Maquinaria = catalogo }; repository.Agregar(uso); }
            uso.Activo = true; await repository.GuardarAsync(ct);
            await auditoria.CambioMaquinariaAsync(permisos.UsuarioId, empresa, antes, Mapear(uso), ct);
        }
    }
    private async Task<(Tarea, int)> ContextoAsync(int tareaId, OperacionEmpresa operacion, bool requiereJornada, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Tarea, tareaId, OperacionEmpresa.Leer, ct);
        var inicial = await tareas.ObtenerAsync(tareaId, ct) ?? throw new RecursoNoDisponibleException();
        var campania = await campanias.BloquearCampaniaAsync(inicial.CampaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var empresa = await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campania.Id, operacion, ct);
        var tarea = await tareas.BloquearAsync(tareaId, ct) ?? throw new RecursoNoDisponibleException();
        if (tarea.CampaniaId != campania.Id) throw new ConflictoAccesoException("El contexto cambió durante la operación.");
        if (!tarea.Activo || tarea.Estado is not ("Pendiente" or "EnCurso") || !campania.Activo || campania.FechaFin.HasValue)
            throw new ConflictoAccesoException("La operación requiere tarea activa Pendiente/EnCurso y campaña activa y abierta.");
        if (requiereJornada && (tarea.Estado != "EnCurso" || !tarea.Ejecuciones.Any(e => e.Activo)))
            throw new ConflictoAccesoException("Los recursos requieren tarea EnCurso y alguna jornada activa.");
        return (tarea, empresa);
    }
    private async Task<Insumo> InsumoAsync(int id, int empresa, bool nuevaUtilizacion, CancellationToken ct)
    {
        var i = await repository.ObtenerInsumoAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (i.EmpresaId != empresa) throw new RecursoNoDisponibleException();
        if (nuevaUtilizacion && !i.Activo) throw Invalido("El insumo seleccionado debe estar activo.", "InsumoId"); return i;
    }
    private async Task<Maquinaria> MaquinariaAsync(int id, int empresa, bool nuevaUtilizacion, CancellationToken ct)
    {
        var m = await repository.ObtenerMaquinariaAsync(id, ct) ?? throw new RecursoNoDisponibleException();
        if (m.EmpresaId != empresa) throw new RecursoNoDisponibleException();
        if (nuevaUtilizacion && !m.Activo) throw Invalido("La maquinaria seleccionada debe estar activa.", "MaquinariaId"); return m;
    }
    private static TareaInsumoDto Mapear(TareaInsumo i) => new(i.TareaId, i.InsumoId, i.Cantidad, i.Activo, i.Insumo.Nombre, i.Insumo.UnidadMedida);
    private static TareaMaquinariaDto Mapear(TareaMaquinaria m) => new(m.TareaId, m.MaquinariaId, m.Activo, m.Maquinaria.Nombre, m.Maquinaria.Identificacion);
    private static ValidationException Invalido(string texto, string campo) => new(new ValidationResult(texto, [campo]), null, null);
}
