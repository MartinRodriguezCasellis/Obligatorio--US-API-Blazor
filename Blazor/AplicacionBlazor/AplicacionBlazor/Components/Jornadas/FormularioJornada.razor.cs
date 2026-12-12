using System.Globalization;
using System.Net;
using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.DTOs.Ejecucion;
using AplicacionBlazor.Services;
using AplicacionBlazor.Components.RecursosTarea;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Jornadas;

public partial class FormularioJornada
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int TareaId { get; set; }
    [Parameter] public EjecucionDto? Original { get; set; }
    [Parameter] public IReadOnlyList<EjecutorDisponibleDto> Ejecutores { get; set; } = [];
    [Parameter] public ContratistaDto? Contratista { get; set; }
    [Parameter] public EventCallback<int> OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private DatosEjecucionDto _modelo = null!;
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private DateTime? _fechaLocal;
    private string? _desfase;
    private bool _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    private readonly CancellationTokenSource _vida = new();
    private IReadOnlyList<TimeSpan> Desfases => _fechaLocal is { } f ? FechasEventos.DesfasesPosibles(f) : [];
    private bool HayHistorico => Original?.RealizadaPorId is { } id && !Ejecutores.Any(u => u.UsuarioId == id);
    private string Historico => Original?.RealizadaPorId is { } id && Sesion.Acceso?.Usuario.Id == id ? Sesion.Acceso.Usuario.NombreCompleto : $"Usuario {Original?.RealizadaPorId}";
    protected override void OnInitialized()
    {
        _modelo = Original is { } e ? new ActualizarEjecucionDto { FechaHoraRealizacion = e.FechaHoraRealizacion, RealizadaPorId = e.RealizadaPorId, SuperficieTrabajadaHa = e.SuperficieTrabajadaHa, Observaciones = e.Observaciones }
            : new CrearEjecucionDto { TareaId = TareaId };
        if (Original is { } original)
        { var local = FechasEventos.HoraUruguaya(original.FechaHoraRealizacion); _fechaLocal = local.DateTime; _desfase = local.Offset.Ticks.ToString(CultureInfo.InvariantCulture); }
        _contexto = new(_modelo); _errores = new(_contexto); _contexto.OnFieldChanged += Modificado; _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores.Clear();
    private void RecursosModificados(RecursosSeleccionados seleccion)
    {
        if (_modelo is not CrearEjecucionDto alta || _guardando || _bloqueado) return;
        alta.InsumosUtilizados = seleccion.Insumos.Count == 0 ? null : seleccion.Insumos;
        alta.MaquinariaUtilizadaIds = seleccion.Maquinarias.Count == 0 ? null : seleccion.Maquinarias;
        _contexto.NotifyFieldChanged(_contexto.Field(nameof(alta.InsumosUtilizados)));
        _contexto.NotifyFieldChanged(_contexto.Field(nameof(alta.MaquinariaUtilizadaIds)));
    }
    private void FechaModificada() { _desfase = null; ActualizarFecha(); }
    private void ElegirDesfase(ChangeEventArgs e) { _desfase = e.Value?.ToString(); ActualizarFecha(); }
    private bool ActualizarFecha()
    {
        TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        var valida = FechasEventos.IntentarConvertir(_fechaLocal, d, out var fecha, out _);
        _modelo.FechaHoraRealizacion = fecha; _contexto.NotifyFieldChanged(_contexto.Field(nameof(_modelo.FechaHoraRealizacion))); return valida;
    }
    private async Task GuardarAsync()
    {
        if (_cerrado || _guardando || _bloqueado || _confirmar) return;
        ActualizarFecha(); var valida = _contexto.Validate();
        TimeSpan? d = long.TryParse(_desfase, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        if (!FechasEventos.IntentarConvertir(_fechaLocal, d, out _, out var error)) { _errores.Add(_contexto.Field(nameof(_modelo.FechaHoraRealizacion)), error.Replace("de ocurrencia", "del trabajo")); valida = false; }
        if (Contratista is not null) _modelo.RealizadaPorId = null;
        else if (_modelo.RealizadaPorId is { } ejecutorId && ejecutorId != Original?.RealizadaPorId && !Ejecutores.Any(u => u.UsuarioId == ejecutorId))
        { _errores.Add(_contexto.Field(nameof(_modelo.RealizadaPorId)), "Elegí un ejecutor disponible de esta tarea o dejá el campo vacío."); valida = false; }
        _contexto.NotifyValidationStateChanged(); if (!valida) return;
        if (Original is null ? !Sesion.PuedeRegistrarJornadas : !Sesion.PuedeCorregirJornadas) { _error = "Ya no tenés permiso para esta operación."; return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            int id;
            if (_modelo is CrearEjecucionDto alta) id = (await Api.CrearAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, alta, _vida.Token)).Id;
            else { id = Original!.Id; await Api.ActualizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, id, (ActualizarEjecucionDto)_modelo, _vida.Token); }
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
