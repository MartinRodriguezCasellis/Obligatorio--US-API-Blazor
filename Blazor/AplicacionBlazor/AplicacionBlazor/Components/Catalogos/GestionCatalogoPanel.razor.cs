using System.Net;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Catalogos;

public partial class GestionCatalogoPanel
{
    [Parameter] public string Catalogo { get; set; } = "";
    [Parameter] public int? Id { get; set; }
    [Parameter] public bool Categoria { get; set; }
    private RegistroCatalogo? _dato;
    private CancellationTokenSource? _consulta;
    private bool _cargando, _cerrado;
    private int _version;
    private string? _error;
    private string Ruta => $"/catalogos/{Catalogo}";
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override async Task OnParametersSetAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = new(); var ct = _consulta.Token;
        _dato = null; _error = null; _cargando = true; _version++;
        await InvokeAsync(StateHasChanged);
        try
        {
            if (!Sesion.PuedeGestionarCatalogos) throw new ApiException("Solo AdministradorGeneral puede administrar catálogos comunes.", HttpStatusCode.Forbidden);
            if (Catalogo is not ("cultivos" or "tipos-evento" or "tipos-tarea") || (Categoria && (Catalogo != "tipos-evento" || Id is null)))
                throw new ApiException("El catálogo o la operación no están disponibles.", HttpStatusCode.NotFound);
            if (Id is { } id)
            {
                var dato = Catalogo switch
                {
                    "cultivos" => PanelCatalogo.Ficha(await Cultivos.ObtenerAsync(id, ct)),
                    "tipos-evento" => PanelCatalogo.Ficha(await TiposEvento.ObtenerAsync(id, ct)),
                    _ => PanelCatalogo.Ficha(await TiposTarea.ObtenerAsync(id, ct))
                };
                if (!ct.IsCancellationRequested) _dato = dato;
            }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private void Guardado(int id) => Navigation.NavigateTo($"{Ruta}/{id}");
    private void Cancelar() => Navigation.NavigateTo(Id.HasValue ? $"{Ruta}/{Id}" : Ruta);
    private async void CambioSesion()
    {
        try { await InvokeAsync(async () => { if (!_cerrado && Sesion.Autenticada) { await OnParametersSetAsync(); StateHasChanged(); } }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    { _cerrado = true; Sesion.Cambio -= CambioSesion; if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); } }
}
