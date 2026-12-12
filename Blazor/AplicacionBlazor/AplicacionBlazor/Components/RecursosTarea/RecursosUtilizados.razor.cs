using System.ComponentModel.DataAnnotations;
using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Insumo;
using AplicacionBlazor.DTOs.Maquinaria;
using AplicacionBlazor.DTOs.RecursosTarea;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.RecursosTarea;

public partial class RecursosUtilizados
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int TareaId { get; set; }
    [Parameter] public bool PermitirGestion { get; set; }
    private sealed class Seleccion
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un recurso disponible de la empresa.")]
        public int RecursoId { get; set; }
    }
    private IReadOnlyList<TareaInsumoDto> _insumos = [];
    private IReadOnlyList<TareaMaquinariaDto> _maquinas = [];
    private IReadOnlyList<InsumoDto> _opcionesInsumo = [];
    private IReadOnlyList<MaquinariaDto> _opcionesMaquina = [];
    private TareaDto? _tarea;
    private CampaniaDto? _campania;
    private TareaInsumoDto? _original;
    private Seleccion _seleccion = new();
    private ActualizarTareaInsumoDto _cantidad = new();
    private EditContext? _edicion;
    private ValidationMessageStore? _errores;
    private string? _modo, _error, _mensaje;
    private (bool Insumo, int Id, string Nombre)? _retirada, _historico;
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando, _opcionesCargando, _guardando, _bloqueado, _descartar, _cerrado;
    private bool Gestion => PermitirGestion && Sesion.PuedeCorregirTareas && _tarea is { Activo: true, Estado: "EnCurso" }
        && _tarea.Avance.JornadasActivas > 0 && _campania is { Activo: true, FechaFin: null };
    protected override Task OnParametersSetAsync() => CargarAsync();
    private void CerrarFormulario()
    {
        if (_edicion is not null) { _edicion.OnFieldChanged -= Modificado; _edicion.OnValidationRequested -= LimpiarValidaciones; }
        _edicion = null; _modo = null; _original = null; _descartar = false; _retirada = null;
    }
    private async Task CargarAsync()
    {
        if (_cerrado) return;
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token;
        CerrarFormulario(); _insumos = []; _maquinas = []; _tarea = null; _campania = null; _error = null; _bloqueado = false; _cargando = true;
        try
        {
            var insumos = Api.ListarInsumosAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, ct);
            var maquinas = Api.ListarMaquinariasAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, ct);
            var tarea = Tareas.ObtenerAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, ct);
            var campania = Campanias.ObtenerAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, ct);
            await Task.WhenAll(insumos, maquinas, tarea, campania); ct.ThrowIfCancellationRequested();
            _insumos = await insumos; _maquinas = await maquinas; _tarea = await tarea; _campania = await campania;
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private void Modificado(object? sender, FieldChangedEventArgs e)
    { _errores?.Clear(e.FieldIdentifier); Edicion.Actualizar(_edicion!.IsModified(), _guardando); }
    private void LimpiarValidaciones(object? sender, ValidationRequestedEventArgs e) => _errores?.Clear();
    private async Task AbrirAsync(bool insumo, int? id = null)
    {
        if (!Gestion || _guardando || _bloqueado || _opcionesCargando || _modo is not null || _retirada is not null) return;
        _error = null; _mensaje = null; _historico = null; _opcionesCargando = true;
        _seleccion = new(); _cantidad = new();
        try
        {
            if (insumo && id is { } actual)
            {
                _original = await Api.ObtenerInsumoAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, actual, _vida.Token);
                if (!_original.Activo) throw new ApiException("El uso cambió. Consultá los totales actuales.", HttpStatusCode.Conflict);
                _seleccion.RecursoId = actual; _cantidad.CantidadTotal = _original.Cantidad;
            }
            else if (insumo)
                _opcionesInsumo = (await InsumosApi.ListarAsync(EmpresaId, _vida.Token))
                    .Where(i => !_insumos.Any(uso => uso.InsumoId == i.Id)).ToArray();
            else _opcionesMaquina = await MaquinariasApi.ListarAsync(EmpresaId, _vida.Token);
            _vida.Token.ThrowIfCancellationRequested();
            _modo = insumo ? "insumo" : "maquinaria";
            _edicion = new(insumo ? _cantidad : _seleccion); _errores = new(_edicion);
            _edicion.OnFieldChanged += Modificado; _edicion.OnValidationRequested += LimpiarValidaciones;
        }
        catch (ApiException e) { if (!_cerrado) _error = e.Message; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _opcionesCargando = false; }
    }
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _descartar || _edicion is null || _modo is null) return;
        if (!Gestion) { _error = "Ya no tenés permiso o la tarea no admite esta corrección."; return; }
        var valido = _edicion.Validate();
        if (_modo == "insumo" && _original is null && !_opcionesInsumo.Any(i => i.Id == _seleccion.RecursoId))
        { _errores!.Add(new FieldIdentifier(_seleccion, nameof(Seleccion.RecursoId)), "Seleccioná un insumo activo de esta empresa."); valido = false; }
        if (_modo == "maquinaria" && !_opcionesMaquina.Any(m => m.Id == _seleccion.RecursoId))
        { _errores!.Add(new FieldIdentifier(_seleccion, nameof(Seleccion.RecursoId)), "Seleccioná maquinaria activa de esta empresa."); valido = false; }
        _edicion.NotifyValidationStateChanged(); if (!valido) return;
        _guardando = true; _error = null; Edicion.Actualizar(_edicion.IsModified(), true);
        try
        {
            if (_modo == "insumo") await Api.EstablecerInsumoAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, _seleccion.RecursoId, _cantidad, _vida.Token);
            else await Api.EstablecerMaquinariaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, _seleccion.RecursoId, _vida.Token);
            _edicion.MarkAsUnmodified(); Edicion.Actualizar(false);
            await CargarAsync();
            _mensaje = _error is null ? "Recurso guardado. Se consultaron nuevamente los totales de la tarea."
                : "Se confirmó el guardado. Consultá los totales cuando vuelva a estar disponible la lectura.";
        }
        catch (ApiException e) { PresentarError(e); }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion?.IsModified() ?? false); }
    }
    private void PresentarError(ApiException e)
    {
        if (_cerrado) return;
        _error = e.Message;
        _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
        if (_bloqueado) _error += " Consultá el estado actual antes de otra operación. No se repetirá la escritura automáticamente.";
        if (_edicion is not null)
        {
            foreach (var campo in e.Errores) _errores!.Add(_edicion.Field(campo.Key), campo.Value);
            _edicion.NotifyValidationStateChanged();
        }
    }
    private void PedirRetirada(bool insumo, int id, string nombre)
    { if (Gestion && !_guardando && !_bloqueado && !_opcionesCargando && _modo is null) { _retirada = (insumo, id, nombre); _historico = null; _mensaje = null; } }
    private async Task RetirarAsync()
    {
        if (!Gestion || _retirada is not { } r || _guardando || _bloqueado) return;
        _guardando = true; Edicion.Actualizar(false, true);
        try
        {
            if (r.Insumo) await Api.InactivarInsumoAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, r.Id, _vida.Token);
            else await Api.InactivarMaquinariaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, r.Id, _vida.Token);
            _historico = r; _mensaje = "Uso retirado de los totales activos; se conserva su historia y las jornadas.";
            Edicion.Actualizar(false); await CargarAsync();
        }
        catch (ApiException e) { _retirada = null; PresentarError(e); }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    private async Task ConsultarHistoricoAsync()
    {
        if (_historico is not { } r || _guardando) return;
        try
        {
            if (r.Insumo) { var d = await Api.ObtenerInsumoAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, r.Id, _vida.Token); _mensaje = $"Historia de {d.Nombre}: cantidad {d.Cantidad:0.###} {d.UnidadMedida}; uso {(d.Activo ? "activo" : "inactivo")}."; }
            else { var d = await Api.ObtenerMaquinariaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, r.Id, _vida.Token); _mensaje = $"Historia de {d.Nombre}: uso {(d.Activo ? "activo" : "inactivo")}."; }
        }
        catch (ApiException e) { PresentarError(e); }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
    }
    private void Cancelar()
    {
        if (_guardando) return;
        if (_edicion?.IsModified() == true) _descartar = true; else Descartar();
    }
    private void Descartar() { CerrarFormulario(); Edicion.Actualizar(false); }
    private async Task ConsultarEstadoAsync() { Descartar(); await CargarAsync(); }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true;
        if (_edicion is not null || _guardando) Edicion.Actualizar(false);
        CerrarFormulario(); if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose();
    }
}
