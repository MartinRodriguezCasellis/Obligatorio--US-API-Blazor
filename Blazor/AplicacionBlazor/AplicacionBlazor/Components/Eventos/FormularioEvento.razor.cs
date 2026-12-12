using System.Globalization;
using System.Net;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.DTOs.TipoEvento;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Eventos;

public partial class FormularioEvento
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public EventoDto? Original { get; set; }
    [Parameter] public IReadOnlyList<TipoEventoDto> Tipos { get; set; } = [];
    [Parameter] public EventCallback<int> OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private DatosEventoDto _modelo = null!;
    private DateTime? _fechaLocal;
    private string? _desfaseElegido;
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private readonly CancellationTokenSource _vida = new();
    private bool _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    private IReadOnlyList<TimeSpan> Desfases => _fechaLocal is { } local ? FechasEventos.DesfasesPosibles(local) : [];
    protected override void OnInitialized()
    {
        if (Original is { } dato)
        {
            _modelo = new ActualizarEventoDto { TipoEventoId = dato.TipoEventoId, FechaHoraOcurrencia = dato.FechaHoraOcurrencia, Latitud = dato.Latitud, Longitud = dato.Longitud, Descripcion = dato.Descripcion };
            var local = FechasEventos.HoraUruguaya(dato.FechaHoraOcurrencia);
            _fechaLocal = local.DateTime;
            _desfaseElegido = local.Offset.Ticks.ToString(CultureInfo.InvariantCulture);
        }
        else _modelo = new CrearEventoDto { CampaniaId = CampaniaId };
        _contexto = new(_modelo); _errores = new(_contexto);
        _contexto.OnFieldChanged += CampoModificado;
        _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void FechaModificada()
    {
        _desfaseElegido = null;
        _errores.Clear(_contexto.Field(nameof(_modelo.FechaHoraOcurrencia)));
        ActualizarFecha();
    }
    private void ElegirDesfase(ChangeEventArgs e)
    {
        _desfaseElegido = e.Value?.ToString();
        ActualizarFecha();
    }
    private void ActualizarFecha()
    {
        TimeSpan? elegido = long.TryParse(_desfaseElegido, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        FechasEventos.IntentarConvertir(_fechaLocal, elegido, out var fecha, out _);
        _modelo.FechaHoraOcurrencia = fecha;
        _contexto.NotifyFieldChanged(_contexto.Field(nameof(_modelo.FechaHoraOcurrencia)));
    }
    private void CampoModificado(object? sender, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? sender, ValidationRequestedEventArgs e) => _errores.Clear();
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _confirmar) return;
        TimeSpan? elegido = long.TryParse(_desfaseElegido, CultureInfo.InvariantCulture, out var ticks) ? TimeSpan.FromTicks(ticks) : null;
        var fechaValida = FechasEventos.IntentarConvertir(_fechaLocal, elegido, out var fecha, out var errorFecha);
        _modelo.FechaHoraOcurrencia = fecha;
        var datosValidos = _contexto.Validate();
        if (!fechaValida)
        {
            if (_fechaLocal.HasValue) _errores.Add(_contexto.Field(nameof(_modelo.FechaHoraOcurrencia)), errorFecha);
            _contexto.NotifyValidationStateChanged(); return;
        }
        if (!datosValidos) return;
        if (Sesion.EmpresaActual?.EmpresaId != EmpresaId || (Original is null ? !Sesion.PuedeRegistrarEventos : !Sesion.PuedeCorregirEventos))
        { _error = "El contexto cambió o ya no tenés permiso para esta operación."; return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            int id;
            if (Original is { } original)
            { await Api.ActualizarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, original.Id, (ActualizarEventoDto)_modelo, _vida.Token); id = original.Id; }
            else
            { var dto = (CrearEventoDto)_modelo; dto.CampaniaId = CampaniaId; id = (await Api.CrearAsync(EmpresaId, EstablecimientoId, PotreroId, dto, _vida.Token)).Id; }
            _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnGuardado.InvokeAsync(id);
        }
        catch (ApiException e)
        {
            _error = e.Message;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " Consultá el estado actual antes de volver a intentar; no se repetirá la escritura automáticamente.";
            foreach (var campo in e.Errores) _errores.Add(_contexto.Field(campo.Key), campo.Value);
            _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync() { _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    { _cerrado = true; await _vida.CancelAsync(); _vida.Dispose(); _contexto.OnFieldChanged -= CampoModificado; _contexto.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false); }
}
