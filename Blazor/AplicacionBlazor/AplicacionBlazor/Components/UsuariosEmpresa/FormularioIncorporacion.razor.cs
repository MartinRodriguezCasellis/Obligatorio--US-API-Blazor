using System.Net;
using AplicacionBlazor.DTOs.UsuariosEmpresa;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.UsuariosEmpresa;

public partial class FormularioIncorporacion
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public EventCallback<IncorporacionUsuarioDto> OnIncorporado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private readonly IncorporarUsuarioDto _datos = new();
    private IReadOnlyList<RolAsignableDto> _roles = [];
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando = true, _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    protected override async Task OnInitializedAsync()
    {
        _contexto = new(_datos); _errores = new(_contexto);
        _contexto.OnFieldChanged += Modificado;
        _contexto.OnValidationRequested += LimpiarErrores;
        try { _roles = await Api.ListarRolesAsignablesAsync(EmpresaId, _vida.Token); }
        catch (ApiException e) { if (!_vida.IsCancellationRequested) { _error = e.Message; _bloqueado = true; } }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _cargando = false; }
    }
    private void Modificado(object? sender, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? sender, ValidationRequestedEventArgs e) => _errores.Clear();
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _confirmar || _cargando || _roles.Count == 0) return;
        if (!Sesion.PuedeAdministrarUsuariosEmpresa || Sesion.EmpresaActual?.EmpresaId != EmpresaId) { _error = "No tenés permiso en la empresa seleccionada."; return; }
        if (!_roles.Any(r => r.RolId == _datos.RolId)) { _errores.Add(_contexto.Field(nameof(_datos.RolId)), "Seleccioná uno de los roles disponibles."); _contexto.NotifyValidationStateChanged(); return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            var dato = await Api.IncorporarAsync(EmpresaId, _datos, _vida.Token);
            _datos.Password = null; _contexto.MarkAsUnmodified(); Edicion.Actualizar(false);
            await OnIncorporado.InvokeAsync(dato);
        }
        catch (ApiException e)
        {
            if (_vida.IsCancellationRequested) return;
            _error = e.Message;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " Consultá los miembros y sus roles en esta empresa antes de volver a intentar; no se repetirá el POST automáticamente.";
            foreach (var campo in e.Errores) _errores.Add(_contexto.Field(campo.Key), campo.Value);
            _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _datos.Password = null; _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync() { _datos.Password = null; _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; _datos.Password = null;
        await _vida.CancelAsync(); _vida.Dispose();
        _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores;
        Edicion.Actualizar(false);
    }
}
