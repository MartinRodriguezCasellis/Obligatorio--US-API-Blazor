using System.Globalization;
using System.Net;
using System.Text.Json;
using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.DTOs.TipoTarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Tareas;

public partial class FormularioTarea
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int? EventoInicial { get; set; }
    [Parameter] public TareaDto? Original { get; set; }
    [Parameter] public IReadOnlyList<TipoTareaDto> Tipos { get; set; } = [];
    [Parameter] public IReadOnlyList<ContratistaDto> Contratistas { get; set; } = [];
    [Parameter] public IReadOnlyList<EventoDto> Eventos { get; set; } = [];
    [Parameter] public JsonElement? Poligono { get; set; }
    [Parameter] public EventCallback<int> OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private DatosTareaDto _modelo = null!;
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private DateTime? _fechaLocal;
    private string? _desfase;
    private bool _usarEvento, _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    private readonly CancellationTokenSource _vida = new();
    private EventoDto? EventoSeleccionado => Eventos.SingleOrDefault(e => e.Id == _modelo.EventoOrigenId);
    private IReadOnlyList<TimeSpan> Desfases => _fechaLocal is { } local ? FechasEventos.DesfasesPosibles(local) : [];
    protected override void OnInitialized()
    {
        _modelo = Original is { } t ? new ActualizarTareaDto { TipoTareaId = t.TipoTareaId, EventoOrigenId = t.EventoOrigenId, ContratistaId = t.ContratistaId, Descripcion = t.Descripcion, Latitud = t.Latitud, Longitud = t.Longitud, SuperficieObjetivoHa = t.SuperficieObjetivoHa } : new CrearTareaDto { CampaniaId = CampaniaId, EventoOrigenId = EventoInicial };
        _usarEvento = _modelo.EventoOrigenId.HasValue && !_modelo.Latitud.HasValue;
        _contexto = new(_modelo); _errores = new(_contexto); _contexto.OnFieldChanged += Modificado; _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores.Clear();
    private void EventoModificado() { if (!_modelo.EventoOrigenId.HasValue) _usarEvento = false; }
    private void ModoUbicacion() { if (_usarEvento) { _modelo.Latitud = null; _modelo.Longitud = null; } NotificarPunto(); }
    private void PuntoSeleccionado(PuntoTarea punto)
    { if (_guardando || _bloqueado || _usarEvento) return; _modelo.Latitud = punto.Latitud; _modelo.Longitud = punto.Longitud; NotificarPunto(); }
    private void NotificarPunto() { _contexto.NotifyFieldChanged(_contexto.Field(nameof(_modelo.Latitud))); _contexto.NotifyFieldChanged(_contexto.Field(nameof(_modelo.Longitud))); }
    private void FechaModificada() { _desfase = null; ActualizarFecha(); }
    private void ElegirDesfase(ChangeEventArgs e) { _desfase = e.Value?.ToString(); ActualizarFecha(); }
    private bool ActualizarFecha()
    {
        if (_modelo is not CrearTareaDto alta) return true;
        TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        var valida = FechasEventos.IntentarConvertir(_fechaLocal, d, out var fecha, out _);
        alta.FechaHoraCreacion = fecha;
        _contexto.NotifyFieldChanged(_contexto.Field(nameof(alta.FechaHoraCreacion))); return valida;
    }
    private async Task GuardarAsync()
    {
        if (_cerrado || _guardando || _bloqueado || _confirmar) return;
        ActualizarFecha(); var valida = _contexto.Validate();
        if (_modelo is CrearTareaDto alta)
        {
            TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
            if (!FechasEventos.IntentarConvertir(_fechaLocal, d, out _, out var error)) { _errores.Add(_contexto.Field(nameof(alta.FechaHoraCreacion)), error.Replace("ocurrencia", "creación")); valida = false; }
        }
        if (!Tipos.Any(t => t.Id == _modelo.TipoTareaId && t.Activo)) { _errores.Add(_contexto.Field(nameof(_modelo.TipoTareaId)), "Elegí un tipo de tarea activo."); valida = false; }
        if (_modelo.EventoOrigenId.HasValue && !Eventos.Any(e => e.Id == _modelo.EventoOrigenId && e.Activo)) { _errores.Add(_contexto.Field(nameof(_modelo.EventoOrigenId)), "Elegí un evento activo de esta campaña o quitá la referencia."); valida = false; }
        if (_modelo.ContratistaId.HasValue && !Contratistas.Any(c => c.Id == _modelo.ContratistaId && c.Activo)) { _errores.Add(_contexto.Field(nameof(_modelo.ContratistaId)), "Elegí un contratista activo de esta empresa o quitá la referencia."); valida = false; }
        _contexto.NotifyValidationStateChanged(); if (!valida) return;
        if (Original is null ? !Sesion.PuedeRegistrarTareas : !Sesion.PuedeCorregirTareas) { _error = "Ya no tenés permiso para esta operación."; return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            int id;
            if (_modelo is CrearTareaDto crear) id = (await Api.CrearAsync(EmpresaId, EstablecimientoId, PotreroId, crear, _vida.Token)).Id;
            else { id = Original!.Id; await Api.ActualizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, id, (ActualizarTareaDto)_modelo, _vida.Token); }
            _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnGuardado.InvokeAsync(id);
        }
        catch (ApiException e)
        {
            if (_cerrado) return; _error = e.Message; _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " Consultá el estado actual antes de otra escritura; no se repetirá automáticamente.";
            foreach (var campo in e.Errores) _errores.Add(_contexto.Field(campo.Key), campo.Value); _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync() { _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    { _cerrado = true; await _vida.CancelAsync(); _vida.Dispose(); _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false); }
}
