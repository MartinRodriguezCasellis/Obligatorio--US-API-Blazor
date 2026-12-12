using System.Globalization;
using System.Net;
using AplicacionBlazor.DTOs.Evaluacion;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Evaluaciones;

public partial class PanelEvaluaciones
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int? EvaluacionId { get; set; }
    [Parameter, EditorRequired] public TareaDto Tarea { get; set; } = null!;
    [Parameter, EditorRequired] public CampaniaDto Campania { get; set; } = null!;
    [Parameter] public EventCallback<int?> OnCambio { get; set; }
    private IReadOnlyList<EvaluacionDto> _lista = [];
    private EvaluacionDto? _seleccion, _original;
    private DatosEvaluacionDto? _modelo;
    private EditContext? _contexto;
    private ValidationMessageStore? _errores;
    private DateTime? _fechaLocal;
    private string? _desfase, _error, _errorCarga;
    private bool _cargando = true, _guardando, _bloqueado, _confirmarBaja, _descartar, _cerrado;
    private readonly CancellationTokenSource _vida = new();
    private bool Gestion => Sesion.PuedeCorregirTareas && Tarea.Activo && Tarea.Estado == "Realizada" && Tarea.EventoOrigenId.HasValue && Tarea.Avance.JornadasActivas > 0 && Campania.Activo;
    private bool Ocupada => _contexto is not null || _guardando || _bloqueado || _confirmarBaja || Edicion.Modificada || Edicion.Guardando;
    private string RutaTarea => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}/tareas/{Tarea.Id}";
    private string Enlace(int id) => $"{RutaTarea}/evaluaciones/{id}";
    private static string Resultado(string dato) => dato switch { "NoResuelto" => "No resuelto", "NoConcluyente" => "No concluyente", _ => dato };
    private string Autor(int id) => Sesion.Acceso?.Usuario is { } u && u.Id == id ? u.NombreCompleto : $"Usuario {id}";
    private IReadOnlyList<TimeSpan> Desfases => _fechaLocal is { } fecha ? FechasEventos.DesfasesPosibles(fecha) : [];
    protected override async Task OnInitializedAsync()
    {
        try
        {
            var lista = await Api.ListarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _vida.Token);
            var seleccion = EvaluacionId is { } id ? await Api.ObtenerAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, id, _vida.Token) : null;
            _vida.Token.ThrowIfCancellationRequested(); _lista = lista; _seleccion = seleccion;
        }
        catch (ApiException e) { if (!_cerrado) _errorCarga = e.Message; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { if (!_cerrado) _cargando = false; }
    }
    private void Abrir(EvaluacionDto? original)
    {
        if (!Gestion || Ocupada) return;
        _original = original; _error = null;
        _modelo = original is { } e ? new ActualizarEvaluacionDto { FechaHoraEvaluacion = e.FechaHoraEvaluacion, Resultado = e.Resultado, Observaciones = e.Observaciones } : new CrearEvaluacionDto { TareaId = Tarea.Id };
        _fechaLocal = null; _desfase = null;
        if (original is { } dato) { var local = FechasEventos.HoraUruguaya(dato.FechaHoraEvaluacion); _fechaLocal = local.DateTime; _desfase = local.Offset.Ticks.ToString(CultureInfo.InvariantCulture); }
        _contexto = new(_modelo); _errores = new(_contexto);
        _contexto.OnFieldChanged += Modificado; _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores!.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto!.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores?.Clear();
    private void FechaModificada() { _desfase = null; ActualizarFecha(); }
    private void ElegirDesfase(ChangeEventArgs e) { _desfase = e.Value?.ToString(); ActualizarFecha(); }
    private bool ActualizarFecha()
    {
        TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        var valida = FechasEventos.IntentarConvertir(_fechaLocal, d, out var fecha, out _);
        _modelo!.FechaHoraEvaluacion = fecha; _contexto!.NotifyFieldChanged(_contexto.Field(nameof(_modelo.FechaHoraEvaluacion))); return valida;
    }
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _descartar || !Gestion || _contexto is null) return;
        var fechaValida = ActualizarFecha(); var valida = _contexto.Validate();
        if (!fechaValida && _fechaLocal.HasValue)
        {
            TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
            FechasEventos.IntentarConvertir(_fechaLocal, d, out _, out var mensaje);
            _errores!.Add(_contexto.Field(nameof(DatosEvaluacionDto.FechaHoraEvaluacion)), mensaje.Replace("de ocurrencia", "de evaluación"));
            _contexto.NotifyValidationStateChanged();
        }
        if (!valida || !fechaValida) return;
        await EscribirAsync(async () =>
        {
            if (_modelo is CrearEvaluacionDto alta) return (await Api.CrearAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, alta, _vida.Token)).Id;
            await Api.ActualizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, _original!.Id, (ActualizarEvaluacionDto)_modelo!, _vida.Token);
            return _original.Id;
        });
    }
    private async Task BajarAsync()
    {
        if (_guardando || _bloqueado || !_confirmarBaja || !Gestion || _seleccion is not { Activo: true } dato) return;
        await EscribirAsync(async () => { await Api.DarDeBajaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, Tarea.Id, dato.Id, _vida.Token); return dato.Id; });
    }
    private async Task EscribirAsync(Func<Task<int>> escribir)
    {
        _guardando = true; _error = null; Edicion.Actualizar(_contexto?.IsModified() ?? false, true);
        try { var id = await escribir(); CerrarFormulario(); await OnCambio.InvokeAsync(id); }
        catch (ApiException e)
        {
            if (_cerrado) return;
            _error = e.Message; _confirmarBaja = false;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
            if (_bloqueado) _error += " Consultá el estado actual antes de otra operación. No se repetirá la escritura automáticamente.";
            if (_contexto is not null)
            {
                foreach (var campo in e.Errores)
                {
                    var nombre = campo.Key.Equals("fechaHoraEvaluacion", StringComparison.OrdinalIgnoreCase) ? nameof(DatosEvaluacionDto.FechaHoraEvaluacion) : campo.Key.Equals("resultado", StringComparison.OrdinalIgnoreCase) ? nameof(DatosEvaluacionDto.Resultado) : campo.Key.Equals("observaciones", StringComparison.OrdinalIgnoreCase) ? nameof(DatosEvaluacionDto.Observaciones) : campo.Key;
                    _errores!.Add(_contexto.Field(nombre), campo.Value);
                }
                _contexto.NotifyValidationStateChanged();
            }
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto?.IsModified() ?? false); }
    }
    private Task CancelarAsync() { if (!_guardando) { if (_contexto?.IsModified() == true && !_bloqueado) _descartar = true; else CerrarFormulario(); } return Task.CompletedTask; }
    private void CerrarFormulario()
    {
        if (_contexto is not null) { _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores; }
        _contexto = null; _modelo = null; _original = null; _fechaLocal = null; _desfase = null; _descartar = false; _confirmarBaja = false; Edicion.Actualizar(false);
    }
    private async Task ConsultarAsync() { CerrarFormulario(); await OnCambio.InvokeAsync(EvaluacionId); }
    public async ValueTask DisposeAsync() { _cerrado = true; await _vida.CancelAsync(); _vida.Dispose(); if (_contexto is not null) CerrarFormulario(); }
}
