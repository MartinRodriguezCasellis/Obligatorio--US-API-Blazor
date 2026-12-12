using AplicacionBlazor.DTOs.Informe;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
namespace AplicacionBlazor.Components.Informes;

public partial class PanelCostosProduccion : IDisposable
{
    [Inject] private ICostosProduccionApiService Api { get; set; } = null!;
    [Inject] private SesionWeb Sesion { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    private CostosProduccionDto? _datos;
    private string _seccion = "Tareas";
    private int _pagina = 1, _tamano = 25;
    private bool _cargando, _cerrado;
    private string? _error;
    private CancellationTokenSource? _consulta;
    private (int, int, int, int) _contexto;
    private string RutaCampania => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}";
    private static string Referencia(ReferenciaHistoriaDto r) => r.Nombre + (r.Activo ? "" : " (referencia inactiva)");
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync()
    {
        var contexto = (EmpresaId, EstablecimientoId, PotreroId, CampaniaId);
        if (_contexto != contexto) { _contexto = contexto; _pagina = 1; _seccion = "Tareas"; }
        return CargarAsync();
    }
    private async Task CargarAsync()
    {
        if (_cerrado) return;
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = new(); var ct = _consulta.Token;
        _datos = null; _error = null; _cargando = true;
        var revision = Sesion.Revision;
        var consulta = new ConsultaCostosProduccionDto { Seccion = _seccion, Pagina = _pagina, TamanoPagina = _tamano };
        try
        {
            var dato = await Api.ConsultarAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, consulta, ct);
            ct.ThrowIfCancellationRequested();
            if (Sesion.Revision == revision) _datos = dato;
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private Task SeccionCambiada(ChangeEventArgs e) { _seccion = e.Value?.ToString() ?? "Tareas"; _pagina = 1; return CargarAsync(); }
    private Task TamanoCambiado(ChangeEventArgs e) { _tamano = int.Parse(e.Value!.ToString()!); _pagina = 1; return CargarAsync(); }
    private Task PaginaAsync(int pagina) { _pagina = pagina; return CargarAsync(); }
    private async void CambioSesion()
    {
        try
        {
            await InvokeAsync(async () =>
            {
                if (_cerrado) return;
                _consulta?.Cancel(); _datos = null; _error = null; _pagina = 1;
                if (Sesion.Autenticada && Sesion.EmpresaActual?.EmpresaId != EmpresaId) Navigation.NavigateTo("/establecimientos");
                else if (Sesion.Autenticada) await CargarAsync();
                StateHasChanged();
            });
        }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public void Dispose() { _cerrado = true; Sesion.Cambio -= CambioSesion; _consulta?.Cancel(); _consulta?.Dispose(); }
}
