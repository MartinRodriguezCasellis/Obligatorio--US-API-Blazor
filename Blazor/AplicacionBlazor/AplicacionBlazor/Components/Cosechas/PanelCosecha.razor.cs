using System.Net;
using System.Text;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Cosecha;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Cosechas;
public partial class PanelCosecha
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
    private CosechaDto? _detalle;
    private Dictionary<int, string> _nombres = [];
    private PrepararCosechaDto _preparacion = new();
    private FinalizarCosechaDto _cierre = new();
    private EditContext? _edicion;
    private ValidationMessageStore? _errores;
    private bool _cargando = true, _finalizar, _confirmar, _descartar, _guardando, _bloqueado, _cerrado;
    private string? _error, _errorCarga;
    private readonly CancellationTokenSource _vida = new();
    private bool Gestion => Sesion.PuedeGestionarCampanias && Tarea.TipoTareaCodigo == "COSECHA" && Tarea.Activo && Tarea.Estado is "Pendiente" or "EnCurso" && Campania.Activo && Campania.FechaFin is null;
    private IEnumerable<CampaniaCultivoDto> Elegibles => Campania.Cultivos.Where(c => c.CampaniaId == CampaniaId && c.Activo && c.Estado == "EnCurso");
    private bool PuedeFinalizar => _detalle is not null && Tarea.Estado == "EnCurso" && Tarea.Avance.JornadasActivas > 0 && Tarea.CostoTotal.HasValue && Elegibles.Any(c => c.Id == _detalle.CampaniaCultivoId);
    private bool Ocupada => Bloqueada || _edicion is not null || _guardando || _bloqueado || Edicion.Modificada || Edicion.Guardando;
    private string Nombre(int id) => _nombres[id];
    protected override async Task OnInitializedAsync()
    {
        Edicion.Cambio += CambioEdicion;
        try
        {
            var dato = await Api.ObtenerAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _vida.Token);
            if (dato is not null && !Campania.Cultivos.Any(c => c.Id == dato.CampaniaCultivoId && c.CampaniaId == CampaniaId))
            { _errorCarga = "La campaña cambió durante la consulta. Consultá el estado actual antes de continuar."; return; }
            var nombres = new Dictionary<int, string>();
            foreach (var cultivo in Campania.Cultivos)
                nombres[cultivo.Id] = (await Cultivos.ObtenerAsync(cultivo.CultivoId, _vida.Token)).Nombre;
            _vida.Token.ThrowIfCancellationRequested(); _detalle = dato; _nombres = nombres;
        }
        catch (ApiException e) { if (!_cerrado) _errorCarga = e.Message; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { if (!_cerrado) _cargando = false; }
    }
    private async void CambioEdicion()
    { try { await InvokeAsync(() => { if (!_cerrado) StateHasChanged(); }); } catch (Exception e) { await DispatchExceptionAsync(e); } }
    private async Task AbrirAsync(bool finalizar)
    {
        if (!Gestion || Ocupada || finalizar && !PuedeFinalizar) return;
        _finalizar = finalizar; _error = null; _cierre = new();
        _preparacion = _detalle is { } d ? new() { CampaniaCultivoId = d.CampaniaCultivoId, ProduccionKg = d.ProduccionKg, SuperficieCosechadaHa = d.SuperficieCosechadaHa, Destino = d.Destino } : new();
        _edicion = new(finalizar ? _cierre : _preparacion); _errores = new(_edicion);
        _edicion.OnFieldChanged += Modificado; _edicion.OnValidationRequested += LimpiarErrores;
        await OnEdicion.InvokeAsync(true);
    }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores!.Clear(e.FieldIdentifier); Edicion.Actualizar(_edicion!.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores?.Clear();
    private async Task PrepararAsync()
    {
        if (_guardando || _bloqueado || _confirmar || _descartar || _edicion is null || !_edicion.Validate()) return;
        if (_finalizar)
        {
            var original = Campania.Cultivos.Single(c => c.Id == _detalle!.CampaniaCultivoId);
            if (_detalle!.ProduccionKg == 0 && string.IsNullOrWhiteSpace(_cierre.Observaciones))
            { ErrorObservaciones("La producción cero exige una explicación nueva en esta confirmación."); return; }
            if (!string.IsNullOrWhiteSpace(_cierre.Observaciones) && Encoding.UTF8.GetByteCount((string.IsNullOrEmpty(original.Observaciones) ? "" : original.Observaciones + "\n\n") + "Cosecha: " + _cierre.Observaciones) > 65535)
            { ErrorObservaciones("Las observaciones completas del cultivo superan los 65535 bytes UTF-8. No se truncó el texto."); return; }
            _confirmar = true;
        }
        else if (!Elegibles.Any(c => c.Id == _preparacion.CampaniaCultivoId))
        { _errores!.Add(_edicion.Field(nameof(PrepararCosechaDto.CampaniaCultivoId)), "Elegí un cultivo elegible de esta campaña."); _edicion.NotifyValidationStateChanged(); }
        else await GuardarAsync();
    }
    private void ErrorObservaciones(string mensaje) { _errores!.Add(_edicion!.Field(nameof(FinalizarCosechaDto.Observaciones)), mensaje); _edicion.NotifyValidationStateChanged(); }
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || !Gestion || _edicion is null || _finalizar && !_confirmar) return;
        _guardando = true; _error = null; Edicion.Actualizar(_edicion.IsModified(), true);
        try
        {
            if (_finalizar) await Api.FinalizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _cierre, _vida.Token);
            else await Api.PrepararAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _preparacion, _vida.Token);
            Limpiar(); Edicion.Actualizar(false); await OnCambio.InvokeAsync();
        }
        catch (ApiException e)
        {
            if (_cerrado) return; _error = e.Message; _confirmar = false;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
            if (_bloqueado) _error += " Consultá el estado actual antes de otra escritura; no se repetirá automáticamente.";
            if (_edicion is not null) { foreach (var campo in e.Errores) { var nombre = campo.Key.Length == 0 ? "" : char.ToUpperInvariant(campo.Key[0]) + campo.Key[1..]; _errores!.Add(_edicion.Field(nombre), campo.Value); } _edicion.NotifyValidationStateChanged(); }
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion?.IsModified() ?? false); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_edicion?.IsModified() == true && !_bloqueado) _descartar = true; else await CerrarAsync(); }
    private void Limpiar() { if (_edicion is not null) { _edicion.OnFieldChanged -= Modificado; _edicion.OnValidationRequested -= LimpiarErrores; } _edicion = null; _confirmar = false; _descartar = false; }
    private async Task CerrarAsync() { Limpiar(); Edicion.Actualizar(false); await OnEdicion.InvokeAsync(false); }
    private async Task ConsultarAsync() { Limpiar(); Edicion.Actualizar(false); await OnCambio.InvokeAsync(); }
    public async ValueTask DisposeAsync() { _cerrado = true; Edicion.Cambio -= CambioEdicion; await _vida.CancelAsync(); _vida.Dispose(); if (_edicion is not null) { Limpiar(); Edicion.Actualizar(false); } }
}
