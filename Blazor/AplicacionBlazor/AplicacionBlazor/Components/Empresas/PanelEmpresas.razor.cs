using AplicacionBlazor.DTOs.Empresa;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Empresas;

public partial class PanelEmpresas
{
    [Parameter] public int? Id { get; set; }
    [Parameter] public bool Gestion { get; set; }
    private IReadOnlyList<EmpresaDto> _lista = [];
    private EmpresaDto? _detalle;
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando, _confirmar, _bajando, _cerrado, _actualizandoAcceso;
    private int _version;
    private string? _error;
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private async Task CargarAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose();
        _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token); var ct = _consulta.Token;
        _lista = []; _detalle = null; _error = null; _confirmar = false; _cargando = true; _version++;
        try
        {
            if (Gestion && !(Id is { } id ? Sesion.PuedeEditarEmpresa(id) : Sesion.PuedeAdministrarEmpresas))
                throw new ApiException("No tenés permiso para administrar esta empresa.", System.Net.HttpStatusCode.Forbidden);
            if (Id is { } empresaId)
            {
                var dato = await Empresas.ObtenerAsync(empresaId, ct);
                if (!ct.IsCancellationRequested) _detalle = dato;
            }
            else if (!Gestion)
            {
                var lista = await Empresas.ListarAsync(ct);
                if (!ct.IsCancellationRequested) _lista = lista;
            }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task ActualizarAccesoAsync()
    {
        _actualizandoAcceso = true;
        try { await Auth.RefrescarAccesoAsync(_vida.Token); }
        finally { _actualizandoAcceso = false; }
    }
    private async Task GuardadoAsync(int id)
    {
        await ActualizarAccesoAsync();
        Navigation.NavigateTo($"/empresas/{id}");
    }
    private void Volver() => Navigation.NavigateTo(Id.HasValue ? $"/empresas/{Id}" : "/empresas");
    private async Task ConsultarYVolverAsync()
    {
        try { await ActualizarAccesoAsync(); Volver(); }
        catch (ApiException e) { _error = e.Message; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
    }
    private async Task ConsultarAsync()
    {
        try { await ActualizarAccesoAsync(); await CargarAsync(); }
        catch (ApiException e) { _error = e.Message; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
    }
    private async Task BajaAsync()
    {
        if (_bajando || !_confirmar || _detalle is not { Activo: true } dato) return;
        _bajando = true; Edicion.Actualizar(false, true);
        try
        {
            await Empresas.DarDeBajaAsync(dato.Id, _vida.Token);
            await ActualizarAccesoAsync();
            await CargarAsync();
        }
        catch (ApiException e)
        { _error = e.Message + " Consultá el estado actual; no se repetirá la baja automáticamente."; _detalle = null; _confirmar = false; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _bajando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    private async void CambioSesion()
    {
        if (_actualizandoAcceso || _cerrado) return;
        try { await InvokeAsync(async () => { if (!_cerrado) { await CargarAsync(); StateHasChanged(); } }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; Sesion.Cambio -= CambioSesion;
        if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false);
    }
}
