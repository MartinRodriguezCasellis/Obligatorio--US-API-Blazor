using System.Net;
using AplicacionBlazor.DTOs.Responsable;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Responsables;

public partial class PanelResponsables
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public bool EstablecimientoActivo { get; set; }
    private IReadOnlyList<ResponsableDto> _lista = [];
    private IReadOnlyList<ResponsableDisponibleDto> _opciones = [];
    private readonly AsignarResponsableDto _datos = new();
    private EditContext _edicion = null!;
    private ValidationMessageStore _errores = null!;
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private (int Empresa, int Establecimiento, bool Activo, long Revision, int? Actual)? _firma;
    private bool _cargando, _guardando, _bloqueado, _gestionPermitida, _descartar, _consultarTrasDescarte, _cerrado;
    private string? _error, _avisoGestion, _mensaje;
    private ResponsableDto? _retirar;
    private bool Gestion => _gestionPermitida && Sesion.Autenticada && Sesion.EmpresaActual?.EmpresaId == EmpresaId && Sesion.PuedeGestionarEstablecimientos;
    private bool Ocupado => _guardando || _bloqueado || _edicion.IsModified() || Edicion.Guardando || _retirar is not null;
    private static string Situacion(ResponsableDto r) => !r.Activo ? "Responsabilidad retirada" :
        r.AccesoVigente ? "Responsabilidad activa con acceso vigente" : "Responsabilidad activa sin acceso vigente";
    protected override void OnInitialized()
    {
        _edicion = new(_datos); _errores = new(_edicion);
        _edicion.OnFieldChanged += Modificado;
        _edicion.OnValidationRequested += Validando;
        Sesion.Cambio += CambioSesion;
    }
    protected override Task OnParametersSetAsync()
    {
        var firma = (EmpresaId, EstablecimientoId, EstablecimientoActivo, Sesion.Revision, Sesion.EmpresaActual?.EmpresaId);
        if (_firma == firma) return Task.CompletedTask;
        _firma = firma; return CargarAsync();
    }
    private void Modificado(object? sender, FieldChangedEventArgs e)
    { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_edicion.IsModified(), _guardando); }
    private void Validando(object? sender, ValidationRequestedEventArgs e) => _errores.Clear();
    private void LimpiarSeleccion()
    {
        _datos.UsuarioId = 0; _edicion.MarkAsUnmodified(); _errores.Clear(); _edicion.NotifyValidationStateChanged();
        Edicion.Actualizar(false, _guardando);
    }
    private async Task CargarAsync(bool conservarMensaje = false)
    {
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token; var empresa = EmpresaId; var establecimiento = EstablecimientoId;
        _lista = []; _opciones = []; _gestionPermitida = false; _retirar = null; _error = null; _avisoGestion = null;
        _cargando = true; _bloqueado = true; LimpiarSeleccion();
        if (!conservarMensaje) _mensaje = null;
        try
        {
            var lista = await Api.ListarAsync(empresa, establecimiento, ct);
            IReadOnlyList<ResponsableDisponibleDto> opciones = [];
            var gestionar = Sesion.PuedeGestionarEstablecimientos;
            if (gestionar)
            {
                try { opciones = await Api.ListarDisponiblesAsync(empresa, establecimiento, ct); }
                catch (ApiException e) when (e.Estado == HttpStatusCode.Forbidden)
                { gestionar = false; if (!ct.IsCancellationRequested) _avisoGestion = e.Message + " Se conserva la consulta autorizada."; }
            }
            if (!ct.IsCancellationRequested)
            { _lista = lista; _opciones = opciones; _gestionPermitida = gestionar; _bloqueado = false; }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task AsignarAsync()
    {
        if (_guardando || _bloqueado || Edicion.Guardando || !Gestion || _retirar is not null) return;
        _guardando = true; _error = null; Edicion.Actualizar(_edicion.IsModified(), true);
        try
        {
            var dato = await Api.AsignarAsync(EmpresaId, EstablecimientoId, _datos, _vida.Token);
            _mensaje = dato.Resultado switch
            {
                "Creada" => $"Responsabilidad asignada a {dato.NombreCompleto}.",
                "Reactivada" => $"Responsabilidad reactivada para {dato.NombreCompleto}.",
                _ => $"{dato.NombreCompleto} ya tenía la responsabilidad activa. No se creó otra asignación."
            };
            await CargarAsync(conservarMensaje: true);
        }
        catch (ApiException e) { MostrarError(e); }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion.IsModified()); }
    }
    private async Task RetirarAsync()
    {
        if (_guardando || _bloqueado || Edicion.Guardando || !Gestion || _retirar is not { } dato) return;
        _guardando = true; _error = null; Edicion.Actualizar(false, true);
        try
        {
            await Api.RetirarAsync(EmpresaId, EstablecimientoId, dato.UsuarioId, _vida.Token);
            _mensaje = $"Responsabilidad retirada de {dato.NombreCompleto}. Se conserva la historia y sus accesos.";
            await CargarAsync(conservarMensaje: true);
        }
        catch (ApiException e) { MostrarError(e); _retirar = null; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_edicion.IsModified()); }
    }
    private void MostrarError(ApiException e)
    {
        _mensaje = null; _error = e.Message;
        _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Conflict;
        if (_bloqueado) _error += " Consultá los responsables actuales antes de otra operación; no se repetirá la escritura automáticamente.";
        if (e.Estado is HttpStatusCode.Forbidden or HttpStatusCode.NotFound) _gestionPermitida = false;
        if (e.Estado == HttpStatusCode.NotFound) { _lista = []; _opciones = []; }
        foreach (var campo in e.Errores) _errores.Add(_edicion.Field(campo.Key), campo.Value);
        _edicion.NotifyValidationStateChanged();
    }
    private void CancelarSeleccion() { if (!_guardando) { _descartar = true; _consultarTrasDescarte = false; } }
    private async Task ConsultarAsync()
    {
        if (_guardando || Edicion.Guardando) return;
        if (_edicion.IsModified() && !_bloqueado) { _descartar = true; _consultarTrasDescarte = true; }
        else await CargarAsync();
    }
    private async Task DescartarAsync()
    {
        _descartar = false; LimpiarSeleccion();
        if (_consultarTrasDescarte) await CargarAsync();
    }
    private async void CambioSesion()
    {
        try { await InvokeAsync(async () => { if (!_cerrado) { await OnParametersSetAsync(); StateHasChanged(); } }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; Sesion.Cambio -= CambioSesion;
        _edicion.OnFieldChanged -= Modificado; _edicion.OnValidationRequested -= Validando;
        if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false);
    }
}
