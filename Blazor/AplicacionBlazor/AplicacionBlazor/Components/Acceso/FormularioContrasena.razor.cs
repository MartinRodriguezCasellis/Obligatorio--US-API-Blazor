using System.Net;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Acceso;

public partial class FormularioContrasena
{
    [Parameter] public bool Restablecimiento { get; set; }
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int UsuarioId { get; set; }
    [Parameter] public string NombreUsuario { get; set; } = "";
    [Parameter] public EventCallback OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private readonly DatosContrasena _datos = new();
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private readonly CancellationTokenSource _vida = new();
    private bool _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error, _mensaje;
    protected override void OnInitialized()
    {
        _datos.Restablecimiento = Restablecimiento; _contexto = new(_datos); _errores = new(_contexto);
        _contexto.OnFieldChanged += Modificado; _contexto.OnValidationRequested += LimpiarErrores;
        Sesion.Cambio += CambioSesion;
    }
    private void Modificado(object? sender, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? sender, ValidationRequestedEventArgs e) => _errores.Clear();
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _confirmar) return;
        _guardando = true; _error = null; _mensaje = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            if (Restablecimiento)
                await Usuarios.RestablecerContrasenaAsync(EmpresaId, UsuarioId, new() { PasswordTemporal = _datos.PasswordNueva }, _vida.Token);
            else
                await Auth.CambiarContrasenaAsync(new() { PasswordActual = _datos.PasswordActual, PasswordNueva = _datos.PasswordNueva }, _vida.Token);
            _datos.Limpiar(); _contexto.MarkAsUnmodified(); Edicion.Actualizar(false);
            _mensaje = "La contraseña se actualizó. Las sesiones ya abiertas siguen vigentes hasta su vencimiento previsto.";
            await OnGuardado.InvokeAsync();
        }
        catch (ApiException e)
        {
            if (_vida.IsCancellationRequested) return;
            _error = e.Message;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " No se repetirá esta escritura automáticamente. Descartá el formulario y comprobá el estado antes de otra operación.";
            foreach (var campo in e.Errores)
                _errores.Add(_contexto.Field(campo.Key == "PasswordTemporal" ? nameof(_datos.PasswordNueva) : campo.Key), campo.Value);
            if (!Restablecimiento && e.Estado == HttpStatusCode.BadRequest && e.Errores.Count == 0)
                _errores.Add(_contexto.Field(nameof(_datos.PasswordActual)), e.Message);
            _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _datos.Limpiar(); _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync()
    { _datos.Limpiar(); _errores.Clear(); _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); _confirmar = false; _mensaje = null; await OnCancelar.InvokeAsync(); }
    private async void CambioSesion()
    {
        try { await InvokeAsync(() => { if (!_cerrado) { _datos.Limpiar(); _errores.Clear(); _contexto.MarkAsUnmodified(); _confirmar = false; _mensaje = null; Edicion.Actualizar(false); StateHasChanged(); } }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; _datos.Limpiar(); Sesion.Cambio -= CambioSesion;
        await _vida.CancelAsync(); _vida.Dispose();
        _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false);
    }
}
