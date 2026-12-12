using AplicacionBlazor.DTOs.UsuariosEmpresa;
using AplicacionBlazor.Services;

namespace AplicacionBlazor.Components.UsuariosEmpresa;

public partial class PanelUsuariosEmpresa
{
    private readonly CancellationTokenSource _vida = new();
    private AsignacionEmpresaDto? _asignacionPendiente;
    private bool _cambiando, _refrescandoAcceso, _mostrarRestablecimiento;
    private static bool RolEmpresarial(string nombre) => nombre is "AdministradorEmpresa" or "IngenieroAgronomo" or "Operario";
    private void SolicitarAsignacion(AsignacionEmpresaDto rol)
    { if (!Edicion.Guardando) { _asignacionPendiente = rol; Edicion.Actualizar(true); } }
    private void CancelarAsignacion()
    { if (!_cambiando) { _asignacionPendiente = null; Edicion.Actualizar(false); } }
    private async Task ConfirmarAsignacionAsync()
    {
        if (_cambiando || _asignacionPendiente is not { } rol || _detalle is not { } usuario || _empresaCargada is not { } empresa) return;
        var propia = Sesion.Acceso?.Usuario.Id == usuario.UsuarioId;
        var confirmada = false;
        _cambiando = true; Edicion.Actualizar(false, true);
        try
        {
            await Api.CambiarAsignacionAsync(empresa, usuario.UsuarioId, rol.RolId, new() { Activo = !rol.Activo }, _vida.Token);
            _asignacionPendiente = null;
            if (propia)
            {
                _refrescandoAcceso = true;
                try { await Auth.RefrescarAccesoAsync(_vida.Token); }
                finally { _refrescandoAcceso = false; }
            }
            _mensaje = "Se actualizó únicamente la asignación seleccionada. Se conservaron la cuenta, las demás asignaciones y la historia.";
            confirmada = true;
        }
        catch (ApiException e)
        { if (!_vida.IsCancellationRequested) { _error = (e.Errores.Count == 0 ? e.Message : string.Join(" ", e.Errores.Values.SelectMany(v => v))) + " Consultá el estado actual antes de otra operación; no se repetirá el PATCH automáticamente."; _detalle = null; _asignacionPendiente = null; } }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _cambiando = false; if (!_cerrado) Edicion.Actualizar(false); }
        if (!confirmada || _cerrado || !Sesion.Autenticada) return;
        if (propia && (!Sesion.PuedeAdministrarUsuariosEmpresa || Sesion.EmpresaActual?.EmpresaId != empresa)) Navigation.NavigateTo("/usuarios");
        else await CargarAsync(conservarResultado: true);
    }
    private async Task RestablecidaAsync()
    {
        _mensaje = "El administrador estableció una contraseña nueva para la cuenta. No se modificaron su actividad ni sus accesos; las sesiones ya abiertas siguen vigentes hasta su vencimiento.";
        await CargarAsync(conservarResultado: true);
    }
}
