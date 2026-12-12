using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Establecimiento;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.DTOs.Potrero;
using AplicacionBlazor.DTOs.TipoEvento;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Eventos;

public partial class PanelEventos
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int? EventoId { get; set; }
    private EstablecimientoDto? _establecimiento;
    private PotreroDto? _potrero;
    private CampaniaDto? _campania;
    private EventoDto? _evento;
    private IReadOnlyList<EventoDto> _lista = [];
    private Dictionary<int, TipoEventoDto> _tipos = [];
    private readonly CancellationTokenSource _vida = new();
    private CancellationTokenSource? _consulta;
    private bool _cargando, _bajando, _confirmarBaja, _consultaTrasBaja, _cerrado;
    private string? _error;
    private string RutaCampania => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}";
    private string RutaLista => $"{RutaCampania}/eventos";
    private string Autor(EventoDto evento) => Sesion.Acceso?.Usuario is { } usuario && usuario.Id == evento.RegistradoPorId
        ? $"{usuario.NombreCompleto} (usuario {usuario.Id})" : $"Usuario {evento.RegistradoPorId}";
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private async Task CargarAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose();
        _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token;
        var empresa = EmpresaId; var establecimiento = EstablecimientoId; var potrero = PotreroId; var campaniaId = CampaniaId; var id = EventoId;
        LimpiarDatos(); _error = null; _cargando = true; _consultaTrasBaja = false;
        await InvokeAsync(StateHasChanged);
        try
        {
            var padre = await EstablecimientosApi.ObtenerAsync(empresa, establecimiento, ct);
            var lote = await PotrerosApi.ObtenerAsync(empresa, establecimiento, potrero, ct);
            var campania = await CampaniasApi.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, ct);
            var dato = id.HasValue ? await Api.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, id.Value, ct) : null;
            var lista = id.HasValue ? [] : await Api.ListarAsync(empresa, establecimiento, potrero, campaniaId, ct);
            var tipos = new Dictionary<int, TipoEventoDto>();
            foreach (var tipoId in (dato is null ? lista : [dato]).Select(e => e.TipoEventoId).Distinct())
                tipos[tipoId] = await TiposApi.ObtenerAsync(tipoId, ct);
            if (!ct.IsCancellationRequested && Sesion.EmpresaActual?.EmpresaId == empresa)
            { _establecimiento = padre; _potrero = lote; _campania = campania; _evento = dato; _lista = lista; _tipos = tipos; }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task DarDeBajaAsync()
    {
        if (_bajando || !_confirmarBaja || _evento is not { Activo: true }) return;
        _bajando = true; _error = null; Edicion.Actualizar(false, true);
        try
        {
            await Api.DarDeBajaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, _evento.Id, _vida.Token);
            Edicion.Actualizar(false); Navigation.NavigateTo(RutaLista);
        }
        catch (ApiException e) { _error = e.Message; _consultaTrasBaja = true; LimpiarDatos(); }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _bajando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    private void LimpiarDatos() { _establecimiento = null; _potrero = null; _campania = null; _evento = null; _lista = []; _tipos = []; _confirmarBaja = false; }
    private async void CambioSesion()
    {
        try
        {
            await InvokeAsync(() =>
            {
                if (!_cerrado && Sesion.EmpresaActual?.EmpresaId != EmpresaId)
                { _consulta?.Cancel(); LimpiarDatos(); if (Sesion.Autenticada) Navigation.NavigateTo("/establecimientos"); }
            });
        }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; Sesion.Cambio -= CambioSesion;
        if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false);
    }
}
