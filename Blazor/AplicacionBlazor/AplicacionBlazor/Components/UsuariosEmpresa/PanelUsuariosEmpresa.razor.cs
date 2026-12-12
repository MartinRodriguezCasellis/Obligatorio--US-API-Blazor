using System.Net;
using AplicacionBlazor.DTOs.UsuariosEmpresa;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.UsuariosEmpresa;

public partial class PanelUsuariosEmpresa
{
    [Parameter] public int? EmpresaId { get; set; }
    [Parameter] public int? UsuarioId { get; set; }
    private IReadOnlyList<UsuarioEmpresaDto> _lista = [];
    private UsuarioEmpresaDto? _detalle;
    private IncorporacionUsuarioDto? _ultimo;
    private CancellationTokenSource? _consulta;
    private int? _empresaCargada;
    private int _version;
    private bool _cargando, _mostrarFormulario, _cerrado;
    private string? _error, _mensaje;
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private Task RecargarAsync() => CargarAsync();
    private async Task CargarAsync(bool conservarResultado = false)
    {
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = new();
        var ct = _consulta.Token; var empresa = Sesion.EmpresaActual?.EmpresaId;
        _empresaCargada = empresa;
        _lista = []; _detalle = null; _error = null; _mostrarFormulario = false; _version++;
        _asignacionPendiente = null; _mostrarRestablecimiento = false;
        if (!conservarResultado) { _mensaje = null; _ultimo = null; }
        _cargando = empresa.HasValue;
        await InvokeAsync(StateHasChanged);
        if (!empresa.HasValue || !Sesion.Autenticada) return;
        try
        {
            if (EmpresaId.HasValue && EmpresaId != empresa)
                throw new ApiException("La ruta no corresponde a la empresa seleccionada. Volvé a su listado sin cambiar el contexto.", HttpStatusCode.NotFound);
            if (UsuarioId is { } id)
            {
                var dato = await Api.ObtenerAsync(empresa.Value, id, ct);
                if (!ct.IsCancellationRequested) _detalle = dato;
            }
            else
            {
                var datos = await Api.ListarAsync(empresa.Value, ct);
                if (!ct.IsCancellationRequested) _lista = datos;
            }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task IncorporadoAsync(IncorporacionUsuarioDto dato)
    {
        if (dato.EmpresaId != Sesion.EmpresaActual?.EmpresaId) return;
        _ultimo = dato;
        _mensaje = dato.UsuarioCreado ? "Se creó la cuenta y su asignación en esta empresa." : dato.Resultado switch
        {
            "Creada" => "Se creó una asignación para la cuenta existente. Se conservaron su nombre, contraseña y accesos anteriores.",
            "Reactivada" => "Se reactivó la asignación existente en esta empresa. La cuenta y sus credenciales se conservaron.",
            _ => "Ese acceso ya estaba activo. No se duplicó la cuenta ni la asignación."
        };
        await CargarAsync(conservarResultado: true);
    }
    private Task CerrarFormularioAsync() => CargarAsync();
    private string RutaDetalle(int usuario) => $"/empresas/{Sesion.EmpresaActual?.EmpresaId}/usuarios/{usuario}";
    private async void CambioSesion()
    {
        try
        {
            await InvokeAsync(async () =>
            {
                if (_cerrado) return;
                if (_refrescandoAcceso) { _consulta?.Cancel(); _lista = []; _detalle = null; _asignacionPendiente = null; StateHasChanged(); return; }
                _consulta?.Cancel(); _lista = []; _detalle = null; _mensaje = null; _ultimo = null; _mostrarFormulario = false; _version++;
                if (Sesion.Autenticada && _empresaCargada != Sesion.EmpresaActual?.EmpresaId && (EmpresaId.HasValue || UsuarioId.HasValue))
                    Navigation.NavigateTo("/usuarios");
                else await CargarAsync();
                StateHasChanged();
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
