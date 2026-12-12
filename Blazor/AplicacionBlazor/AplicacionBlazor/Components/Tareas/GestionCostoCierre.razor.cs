using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Tareas;

public partial class GestionCostoCierre
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter, EditorRequired] public TareaDto Tarea { get; set; } = null!;
    [Parameter, EditorRequired] public CampaniaDto Campania { get; set; } = null!;
    [Parameter] public bool Bloqueada { get; set; }
    [Parameter] public EventCallback OnCambio { get; set; }
    [Parameter] public EventCallback<bool> OnEdicion { get; set; }
    private ActualizarCostoTareaDto _costo = new();
    private CancelarTareaDto _cancelacion = new();
    private EditContext? _edicion;
    private ValidationMessageStore? _errores;
    private string? _modo, _error;
    private bool _confirmar, _descartar, _guardando, _bloqueado, _cerrado;
    private readonly CancellationTokenSource _vida = new();
    private bool Gestion => Sesion.PuedeCorregirTareas && Tarea.Activo && Tarea.Estado is "Pendiente" or "EnCurso" && Campania.Activo && Campania.FechaFin is null;
    private bool PuedeFinalizar => Tarea.TipoTareaCodigo != "COSECHA" && Tarea.Estado == "EnCurso" && Tarea.Avance.JornadasActivas > 0 && Tarea.CostoTotal.HasValue;
    private bool Ocupada => Bloqueada || _modo is not null || _guardando || _bloqueado || Edicion.Modificada || Edicion.Guardando;
    protected override void OnInitialized() => Edicion.Cambio += CambioEdicion;
    private async void CambioEdicion()
    {
        try { await InvokeAsync(() => { if (!_cerrado) StateHasChanged(); }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }

    private async Task AbrirAsync(string modo)
    {
        if (!Gestion || Ocupada || modo == "finalizar" && !PuedeFinalizar || modo == "cancelar" && Tarea.CostoTotal is null) return;
        _modo = modo; _error = null; _confirmar = modo == "finalizar";
        _costo = new() { CostoTotal = Tarea.CostoTotal }; _cancelacion = new();
        if (modo != "finalizar")
        {
            _edicion = new(modo == "costo" ? _costo : _cancelacion); _errores = new(_edicion);
            _edicion.OnFieldChanged += Modificado; _edicion.OnValidationRequested += LimpiarErrores;
        }
        await OnEdicion.InvokeAsync(true);
    }
    private void Modificado(object? sender, FieldChangedEventArgs e)
    { _errores?.Clear(e.FieldIdentifier); Edicion.Actualizar(_edicion!.IsModified(), _guardando); }
    private void LimpiarErrores(object? sender, ValidationRequestedEventArgs e) => _errores?.Clear();
    private async Task PrepararAsync()
    {
        if (_guardando || _bloqueado || _confirmar || _descartar || _edicion is null) return;
        if (!_edicion.Validate()) return;
        if (_modo == "cancelar")
        {
            if (Encoding.UTF8.GetByteCount(Tarea.Descripcion + "\n\nMotivo de cancelación: " + _cancelacion.Motivo) > 65535)
            { _errores!.Add(_edicion.Field(nameof(CancelarTareaDto.Motivo)), "La descripción original y el motivo completo superan los 65535 bytes UTF-8. No se guardó ni truncó el texto."); _edicion.NotifyValidationStateChanged(); return; }
            _confirmar = true;
        }
        else await GuardarAsync();
    }
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _descartar || _modo is null || !Gestion || _modo != "costo" && !_confirmar) return;
        _guardando = true; _error = null; Edicion.Actualizar(_edicion?.IsModified() ?? false, true);
        var ct = _vida.Token;
        try
        {
            if (_modo == "costo") await Api.EstablecerCostoAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _costo, ct);
            else if (_modo == "finalizar") await Api.FinalizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, ct);
            else await Api.CancelarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _cancelacion, ct);
            _edicion?.MarkAsUnmodified(); Edicion.Actualizar(false);
            await OnCambio.InvokeAsync();
        }
        catch (ApiException e)
        {
            if (_cerrado) return;
            _error = e.Message; _confirmar = false;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
            if (_bloqueado) _error += " Consultá el detalle actual antes de otra operación. No se repetirá la escritura automáticamente.";
            if (_edicion is not null)
            {
                foreach (var campo in e.Errores)
                {
                    var nombre = campo.Key.Equals("costoTotal", StringComparison.OrdinalIgnoreCase) ? nameof(ActualizarCostoTareaDto.CostoTotal)
                        : campo.Key.Equals("motivo", StringComparison.OrdinalIgnoreCase) ? nameof(CancelarTareaDto.Motivo) : campo.Key;
                    _errores!.Add(_edicion.Field(nombre), campo.Value);
                }
                _edicion.NotifyValidationStateChanged();
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion?.IsModified() ?? false); }
    }
    private async Task CancelarEdicionAsync()
    { if (_guardando) return; if (_edicion?.IsModified() == true && !_bloqueado) _descartar = true; else await CerrarAsync(); }
    private async Task VolverAsync() { if (_guardando) return; if (_modo == "finalizar") await CerrarAsync(); else _confirmar = false; }
    private void Limpiar()
    {
        if (_edicion is not null) { _edicion.OnFieldChanged -= Modificado; _edicion.OnValidationRequested -= LimpiarErrores; }
        _edicion = null; _modo = null; _confirmar = false; _descartar = false;
    }
    private async Task CerrarAsync() { Limpiar(); Edicion.Actualizar(false); await OnEdicion.InvokeAsync(false); }
    private async Task ConsultarAsync() { Limpiar(); Edicion.Actualizar(false); await OnCambio.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    { _cerrado = true; Edicion.Cambio -= CambioEdicion; Limpiar(); await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false); }
}
