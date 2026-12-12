using System.Security.Claims;
using AplicacionBlazor.DTOs.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace AplicacionBlazor.Estado;

public sealed class SesionWeb(TimeProvider reloj) : AuthenticationStateProvider, IDisposable
{
    private string? _token;
    private DateTimeOffset _vencimiento;
    private CancellationTokenSource? _espera;
    private Task? _vigilar;
    private ClaimsPrincipal _usuario = new(new ClaimsIdentity());

    public MiAccesoDto? Acceso { get; private set; }
    public EmpresaAccesibleDto? EmpresaActual { get; private set; }
    public string? Aviso { get; private set; }
    public long Revision { get; private set; }
    public bool Autenticada => _token is not null && _vencimiento > reloj.GetUtcNow();
    public bool PuedeGestionarCatalogos => Autenticada && Acceso is { AdministradorGeneral: true };
    public bool PuedeGestionarEstablecimientos => Acceso is { } acceso && EmpresaActual is { } empresa && Autenticada &&
        (acceso.AdministradorGeneral || empresa.Roles.Any(r => r.Nombre == "AdministradorEmpresa"));
    public bool PuedeCrearEstablecimientos => PuedeGestionarEstablecimientos;
    public bool PuedeAdministrarUsuariosEmpresa => PuedeGestionarEstablecimientos;
    public bool PuedeGestionarRecursos => PuedeGestionarEstablecimientos;
    public bool PuedeRegistrarTareas => PuedeRegistrarEventos;
    public bool PuedeCorregirTareas => PuedeCorregirEventos;
    public bool PuedeRegistrarJornadas => PuedeRegistrarTareas;
    public bool PuedeCorregirJornadas => PuedeCorregirTareas;
    public bool PuedeGestionarPotreros => PuedeGestionarEstablecimientos;
    public bool PuedeGestionarCampanias => Acceso is { } acceso && EmpresaActual is { } empresa && Autenticada &&
        (acceso.AdministradorGeneral || empresa.Roles.Any(r => r.Nombre is "AdministradorEmpresa" or "IngenieroAgronomo"));
    public bool PuedeRegistrarEventos => Acceso is { } acceso && EmpresaActual is { } empresa && Autenticada &&
        (acceso.AdministradorGeneral || empresa.Roles.Any(r => r.Nombre is "AdministradorEmpresa" or "IngenieroAgronomo" or "Operario"));
    public bool PuedeCorregirEventos => Acceso is { } acceso && EmpresaActual is { } empresa && Autenticada &&
        (acceso.AdministradorGeneral || empresa.Roles.Any(r => r.Nombre is "AdministradorEmpresa" or "IngenieroAgronomo"));
    public bool PuedeAdministrarEmpresas => Autenticada && Acceso?.AdministradorGeneral == true;
    public bool PuedeEditarEmpresa(int empresaId) => Autenticada && (PuedeAdministrarEmpresas ||
        Acceso?.Empresas.Any(e => e.EmpresaId == empresaId && e.Roles.Any(r => r.Nombre == "AdministradorEmpresa")) == true);

    public event Action? Cambio;

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(Autenticada ? _usuario : new(new ClaimsIdentity())));

    public void Iniciar(LoginRespuestaDto login, MiAccesoDto acceso)
    {
        if (string.IsNullOrWhiteSpace(login.Token) || login.Tipo != "Bearer" ||
            login.VenceEnUtc <= reloj.GetUtcNow() || acceso.Usuario.Id != login.Usuario.Id)
            throw new InvalidOperationException("La respuesta de acceso no es válida.");
        CancelarEspera();
        _token = login.Token;
        _vencimiento = login.VenceEnUtc;
        Acceso = acceso;
        EmpresaActual = acceso.Empresas.Count == 1 ? acceso.Empresas[0] : null;
        Aviso = null;
        Revision++;
        _usuario = new(new ClaimsIdentity([
            new(ClaimTypes.NameIdentifier, acceso.Usuario.Id.ToString()),
            new(ClaimTypes.Name, acceso.Usuario.NombreCompleto)], "SesionSiga"));
        Notificar();
        _espera = new();
        _vigilar = VigilarVencimientoAsync(_vencimiento - reloj.GetUtcNow(), _espera.Token);
    }

    public void ActualizarAcceso(MiAccesoDto acceso)
    {
        if (!Autenticada || Acceso is null || acceso is null || acceso.Usuario is null || acceso.Empresas is null || acceso.Usuario.Id != Acceso.Usuario.Id)
            throw new InvalidOperationException("La identidad actualizada no coincide con la sesión.");
        var anterior = EmpresaActual?.EmpresaId;
        Acceso = acceso;
        EmpresaActual = acceso.Empresas.SingleOrDefault(e => e.EmpresaId == anterior)
            ?? (acceso.Empresas.Count == 1 ? acceso.Empresas[0] : null);
        Aviso = anterior.HasValue && EmpresaActual?.EmpresaId != anterior
            ? "Tus accesos se actualizaron. La empresa anterior ya no está disponible; revisá la empresa actual o seleccioná otra disponible."
            : "Tus empresas y roles se actualizaron con la API.";
        Revision++;
        _usuario = new(new ClaimsIdentity([
            new(ClaimTypes.NameIdentifier, acceso.Usuario.Id.ToString()),
            new(ClaimTypes.Name, acceso.Usuario.NombreCompleto)], "SesionSiga"));
        Notificar();
    }

    public void SeleccionarEmpresa(int id)
    {
        if (!Autenticada) return;
        var empresa = Acceso!.Empresas.SingleOrDefault(e => e.EmpresaId == id);
        if (empresa is null || EmpresaActual?.EmpresaId == id) return;
        EmpresaActual = empresa;
        Aviso = null;
        Cambio?.Invoke();
    }

    internal string? ObtenerToken()
    {
        if (_token is not null && !Autenticada) Cerrar("La sesión venció. Ingresá nuevamente.");
        return _token;
    }

    public void Cerrar(string? aviso = null)
    {
        CancelarEspera();
        _token = null;
        Acceso = null;
        EmpresaActual = null;
        Aviso = aviso;
        _usuario = new(new ClaimsIdentity());
        Revision++;
        Notificar();
    }

    private async Task VigilarVencimientoAsync(TimeSpan demora, CancellationToken ct)
    {
        try
        {
            await Task.Delay(demora > TimeSpan.Zero ? demora : TimeSpan.Zero, reloj, ct);
            if (!ct.IsCancellationRequested) Cerrar("La sesión venció. Ingresá nuevamente.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
    }

    private void Notificar()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        Cambio?.Invoke();
    }

    private void CancelarEspera() { _espera?.Cancel(); _espera?.Dispose(); _espera = null; }
    public void Dispose() => CancelarEspera();
}
