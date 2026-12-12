using System.Net;
using System.Text;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Cosecha;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Cosechas;
public partial class PerdidaCultivo
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter, EditorRequired] public CampaniaCultivoDto Cultivo { get; set; } = null!;
    [Parameter] public string Nombre { get; set; } = "";
    [Parameter] public EventCallback OnCambio { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private PerderCultivoDto _modelo = new();
    private EditContext _edicion = null!;
    private ValidationMessageStore _errores = null!;
    private bool _confirmar, _descartar, _guardando, _bloqueado, _cerrado;
    private string? _error;
    private readonly CancellationTokenSource _vida = new();
    protected override void OnInitialized() { _edicion = new(_modelo); _errores = new(_edicion); _edicion.OnFieldChanged += Modificado; _edicion.OnValidationRequested += LimpiarErrores; }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_edicion.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores.Clear();
    private Task RevisarAsync()
    {
        if (_guardando || _bloqueado || _confirmar || _descartar || !_edicion.Validate()) return Task.CompletedTask;
        var completo = (string.IsNullOrEmpty(Cultivo.Observaciones) ? "" : Cultivo.Observaciones + "\n\n") + "Pérdida: " + _modelo.Observaciones;
        if (Encoding.UTF8.GetByteCount(completo) > 65535) { _errores.Add(_edicion.Field(nameof(_modelo.Observaciones)), "Las observaciones completas superan los 65535 bytes UTF-8. No se truncó el texto."); _edicion.NotifyValidationStateChanged(); }
        else _confirmar = true;
        return Task.CompletedTask;
    }
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || !_confirmar || !Sesion.PuedeGestionarCampanias) return;
        _guardando = true; _error = null; Edicion.Actualizar(_edicion.IsModified(), true);
        try { await Api.PerderAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Cultivo.Id, _modelo, _vida.Token); _edicion.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCambio.InvokeAsync(); }
        catch (ApiException e)
        {
            if (_cerrado) return; _error = e.Message; _confirmar = false;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
            if (_bloqueado) _error += " Consultá la campaña actual antes de otra escritura; no se repetirá automáticamente.";
            foreach (var campo in e.Errores) { var nombre = campo.Key.Length == 0 ? "" : char.ToUpperInvariant(campo.Key[0]) + campo.Key[1..]; _errores.Add(_edicion.Field(nombre), campo.Value); } _edicion.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_edicion.IsModified() && !_bloqueado) _descartar = true; else await CerrarAsync(); }
    private async Task CerrarAsync() { _edicion.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    private async Task ConsultarAsync() { _edicion.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCambio.InvokeAsync(); }
    public async ValueTask DisposeAsync() { _cerrado = true; await _vida.CancelAsync(); _vida.Dispose(); _edicion.OnFieldChanged -= Modificado; _edicion.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false); }
}
