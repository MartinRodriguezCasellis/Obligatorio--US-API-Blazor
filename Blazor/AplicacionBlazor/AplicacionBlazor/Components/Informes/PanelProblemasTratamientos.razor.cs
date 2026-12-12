using AplicacionBlazor.DTOs.Informe;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
namespace AplicacionBlazor.Components.Informes;

public partial class PanelProblemasTratamientos : IDisposable
{
    [Inject] private IProblemasTratamientosApiService Api { get; set; } = null!;
    [Inject] private SesionWeb Sesion { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Parameter] public int EmpresaId { get; set; }
    private ConsultaProblemasTratamientosDto _filtros = new();
    private EditContext _formulario = null!;
    private ConsultaProblemasTratamientosDto? _aplicada;
    private ProblemasTratamientosDto? _datos;
    private CancellationTokenSource? _consulta;
    private int _empresa, _pagina = 1, _tamano = 25;
    private int? _grupo;
    private string _seccion = "Frecuencias";
    private string? _error;
    private bool _cargando, _cerrado;
    protected override void OnInitialized()
    {
        _formulario = new(_filtros); _formulario.OnFieldChanged += FiltrosCambiados;
        Sesion.Cambio += CambioSesion;
    }
    protected override void OnParametersSet()
    {
        if (_empresa != EmpresaId) { _empresa = EmpresaId; Reiniciar(); }
        if (!ContextoCorrecto) _error = "La empresa no está disponible en el contexto seleccionado.";
    }
    private bool ContextoCorrecto => Sesion.Autenticada && EmpresaId > 0 && Sesion.EmpresaActual?.EmpresaId == EmpresaId;
    private void RetirarDatos()
    {
        _consulta?.Cancel(); _datos = null; _error = null; _aplicada = null;
        _cargando = false; _pagina = 1; _grupo = null; _seccion = "Frecuencias";
    }
    private void Reiniciar()
    {
        RetirarDatos();
        _formulario.OnFieldChanged -= FiltrosCambiados;
        _filtros = new(); _formulario = new(_filtros); _formulario.OnFieldChanged += FiltrosCambiados;
    }
    private void FiltrosCambiados(object? sender, FieldChangedEventArgs e) => RetirarDatos();
    private Task ConsultarAsync()
    {
        if (_cargando) return Task.CompletedTask;
        _pagina = 1; _grupo = null; _seccion = "Frecuencias";
        _aplicada = _filtros with { };
        return CargarAsync();
    }
    private async Task CargarAsync()
    {
        if (_cerrado || _aplicada is null) return;
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = new(); var ct = _consulta.Token;
        _datos = null; _error = null; _cargando = true; var revision = Sesion.Revision;
        var q = _aplicada with { Seccion = _seccion, Pagina = _pagina, TamanoPagina = _tamano, TareaReferenciaId = _grupo };
        try
        {
            var dato = await Api.ConsultarAsync(EmpresaId, q, ct);
            ct.ThrowIfCancellationRequested();
            if (Sesion.Revision == revision) _datos = dato;
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private Task SeccionCambiada(ChangeEventArgs e)
    {
        _seccion = e.Value?.ToString() ?? "Frecuencias"; _pagina = 1;
        if (_seccion != "Tareas") _grupo = null;
        return CargarAsync();
    }
    private Task TamanoCambiado(ChangeEventArgs e) { _tamano = int.Parse(e.Value!.ToString()!); _pagina = 1; return CargarAsync(); }
    private Task PaginaAsync(int pagina) { _pagina = pagina; return CargarAsync(); }
    private Task VerGrupoAsync(int referencia) { _grupo = referencia; _seccion = "Tareas"; _pagina = 1; return CargarAsync(); }
    private Task VolverComparacionAsync() { _grupo = null; _seccion = "Tratamientos"; _pagina = 1; return CargarAsync(); }
    private static string Referencia(ReferenciaHistoriaDto r) => r.Nombre + (r.Activo ? "" : " (referencia inactiva)");
    private static string Tiempo(long? segundos) => segundos.HasValue ? TimeSpan.FromSeconds(segundos.Value).ToString(@"d\.hh\:mm\:ss") : "Sin comprobación";
    private static string Resultado(string? resultado) => resultado switch
    { null => "Sin evaluar", "NoConcluyente" => "No concluyente", "NoResuelto" => "No resuelto", _ => resultado };
    private string RutaCampania(TareaTratamientoDto t) => $"/empresas/{EmpresaId}/establecimientos/{t.Contexto.Establecimiento.Id}/potreros/{t.Contexto.Potrero.Id}/campanias/{t.Contexto.CampaniaId}";
    private async void CambioSesion()
    {
        try
        {
            await InvokeAsync(() =>
            {
                if (_cerrado) return;
                Reiniciar();
                if (Sesion.Autenticada && !ContextoCorrecto) Navigation.NavigateTo("/establecimientos");
                StateHasChanged();
            });
        }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public void Dispose()
    {
        _cerrado = true; Sesion.Cambio -= CambioSesion; _formulario.OnFieldChanged -= FiltrosCambiados;
        _consulta?.Cancel(); _consulta?.Dispose();
    }
}
