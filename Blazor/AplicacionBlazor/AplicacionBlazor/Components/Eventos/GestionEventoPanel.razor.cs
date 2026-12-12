using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Establecimiento;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.DTOs.Potrero;
using AplicacionBlazor.DTOs.TipoEvento;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Eventos;

public partial class GestionEventoPanel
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
    private IReadOnlyList<TipoEventoDto> _tipos = [];
    private CancellationTokenSource? _consulta;
    private bool _cargando, _cerrado;
    private string? _error;
    private string RutaLista => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}/eventos";
    private string RutaOrigen => EventoId.HasValue ? $"{RutaLista}/{EventoId}" : RutaLista;
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override async Task OnParametersSetAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = new(); var ct = _consulta.Token;
        var empresa = EmpresaId; var establecimiento = EstablecimientoId; var potrero = PotreroId; var campaniaId = CampaniaId; var id = EventoId;
        LimpiarDatos(); _error = null; _cargando = true;
        try
        {
            if (id.HasValue ? !Sesion.PuedeCorregirEventos : !Sesion.PuedeRegistrarEventos)
                throw new ApiException("No tenés permiso para esta gestión de eventos.", HttpStatusCode.Forbidden);
            var padre = await EstablecimientosApi.ObtenerAsync(empresa, establecimiento, ct);
            var lote = await PotrerosApi.ObtenerAsync(empresa, establecimiento, potrero, ct);
            var campania = await CampaniasApi.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, ct);
            var dato = id.HasValue ? await Api.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, id.Value, ct) : null;
            if (!id.HasValue && (!campania.Activo || campania.FechaFin.HasValue))
                throw new ApiException("El alta normal de eventos requiere una campaña activa y abierta.", HttpStatusCode.Conflict);
            var opciones = (await TiposApi.ListarAsync(ct)).Where(t => t.Activo).ToList();
            if (dato is not null && !opciones.Any(t => t.Id == dato.TipoEventoId)) opciones.Add(await TiposApi.ObtenerAsync(dato.TipoEventoId, ct));
            if (!ct.IsCancellationRequested && Sesion.EmpresaActual?.EmpresaId == empresa)
            { _establecimiento = padre; _potrero = lote; _campania = campania; _evento = dato; _tipos = opciones; }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private void Guardado(int id) => Navigation.NavigateTo($"{RutaLista}/{id}");
    private void Cancelar() => Navigation.NavigateTo(RutaOrigen);
    private void LimpiarDatos() { _establecimiento = null; _potrero = null; _campania = null; _evento = null; _tipos = []; }
    private async void CambioSesion()
    {
        try { await InvokeAsync(() => { if (!_cerrado && Sesion.EmpresaActual?.EmpresaId != EmpresaId) { _consulta?.Cancel(); LimpiarDatos(); if (Sesion.Autenticada) Navigation.NavigateTo("/establecimientos"); } }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    { _cerrado = true; Sesion.Cambio -= CambioSesion; if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); } }
}
