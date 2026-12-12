using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.DTOs.Ejecucion;
using AplicacionBlazor.DTOs.Establecimiento;
using AplicacionBlazor.DTOs.Potrero;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Jornadas;

public partial class PanelJornadas
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int TareaId { get; set; }
    [Parameter] public int? JornadaId { get; set; }
    [Parameter] public bool Crear { get; set; }
    [Parameter] public bool Editar { get; set; }
    private EstablecimientoDto? _establecimiento;
    private PotreroDto? _potrero;
    private CampaniaDto? _campania;
    private TareaDto? _tarea;
    private EjecucionDto? _jornada;
    private ContratistaDto? _contratista;
    private IReadOnlyList<EjecucionDto> _lista = [];
    private IReadOnlyList<EjecutorDisponibleDto> _ejecutores = [];
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando, _bajando, _confirmar, _cerrado, _selectorDisponible;
    private int _version;
    private string? _error;
    private string RutaCampania => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}";
    private string RutaTarea => $"{RutaCampania}/tareas/{TareaId}";
    private string RutaLista => RutaTarea + "/jornadas";
    private static bool Habilitada(TareaDto t, CampaniaDto c) => t.Activo && t.Estado is ("Pendiente" or "EnCurso") && c.Activo && c.FechaFin is null;
    private string Persona(int id) => Sesion.Acceso?.Usuario is { } u && u.Id == id ? u.NombreCompleto
        : _ejecutores.FirstOrDefault(u => u.UsuarioId == id)?.NombreCompleto ?? $"Usuario {id}";
    private string Ejecutor(EjecucionDto e) => _contratista is { } c ? $"Contratista: {c.NombreORazonSocial}"
        : e.RealizadaPorId is { } id ? Persona(id) : "Sin ejecutor interno identificado";
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private void Limpiar()
    { _establecimiento = null; _potrero = null; _campania = null; _tarea = null; _jornada = null; _contratista = null; _lista = []; _ejecutores = []; _confirmar = false; _selectorDisponible = false; _version++; }
    private async Task CargarAsync()
    {
        if (_cerrado) return;
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token; var revision = Sesion.Revision;
        var empresa = EmpresaId; var establecimiento = EstablecimientoId; var potrero = PotreroId; var campania = CampaniaId; var tarea = TareaId; var jornada = JornadaId;
        Limpiar(); _error = null; _cargando = true;
        try
        {
            ContextoRecursos.Exigir(Sesion, empresa, revision);
            if (Crear && !Sesion.PuedeRegistrarJornadas || Editar && !Sesion.PuedeCorregirJornadas)
                throw new ApiException("No tenés permiso para esta operación de jornadas.", HttpStatusCode.Forbidden);
            var padrePendiente = Establecimientos.ObtenerAsync(empresa, establecimiento, ct);
            var lotePendiente = Potreros.ObtenerAsync(empresa, establecimiento, potrero, ct);
            var campaniaPendiente = Campanias.ObtenerAsync(empresa, establecimiento, potrero, campania, ct);
            var tareaPendiente = Tareas.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, ct);
            var jornadaPendiente = jornada.HasValue ? Api.ObtenerAsync(empresa, establecimiento, potrero, campania, tarea, jornada.Value, ct) : Task.FromResult<EjecucionDto>(null!);
            await Task.WhenAll(padrePendiente, lotePendiente, campaniaPendiente, tareaPendiente, jornadaPendiente);
            var padre = await padrePendiente; var lote = await lotePendiente; var c = await campaniaPendiente; var t = await tareaPendiente; var e = await jornadaPendiente;
            if ((Crear || Editar) && !Habilitada(t, c))
                throw new ApiException("La operación requiere tarea activa Pendiente/EnCurso y campaña activa y abierta. Consultá su historia sin modificarla.", HttpStatusCode.Conflict);
            var listaPendiente = Crear || Editar || jornada.HasValue ? Task.FromResult<IReadOnlyList<EjecucionDto>>([]) : Api.ListarAsync(empresa, establecimiento, potrero, campania, tarea, ct);
            var soloConsulta = !Crear && !Editar;
            var selectorDisponible = true;
            async Task<IReadOnlyList<EjecutorDisponibleDto>> ConsultarEjecutoresAsync()
            {
                try { return await Api.ListarEjecutoresAsync(empresa, establecimiento, potrero, campania, tarea, ct); }
                catch (ApiException error) when (soloConsulta && error.Estado == HttpStatusCode.Forbidden)
                { selectorDisponible = false; return []; }
            }
            var ejecutoresPendientes = ConsultarEjecutoresAsync();
            var contratistaPendiente = t.ContratistaId is { } co ? Contratistas.ObtenerAsync(empresa, co, ct) : Task.FromResult<ContratistaDto>(null!);
            await Task.WhenAll(listaPendiente, ejecutoresPendientes, contratistaPendiente);
            ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(Sesion, empresa, revision);
            _establecimiento = padre; _potrero = lote; _campania = c; _tarea = t; _jornada = e;
            _lista = await listaPendiente; _ejecutores = await ejecutoresPendientes; _contratista = await contratistaPendiente; _selectorDisponible = selectorDisponible;
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private void Guardado(int id) => Navigation.NavigateTo($"{RutaLista}/{id}");
    private void Cancelar() => Navigation.NavigateTo(JornadaId.HasValue ? $"{RutaLista}/{JornadaId}" : RutaLista);
    private async Task BajarAsync()
    {
        if (_bajando || !_confirmar || _jornada is not { } e) return;
        _bajando = true; Edicion.Actualizar(false, true);
        try
        {
            await Api.DarDeBajaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, TareaId, e.Id, _vida.Token);
            Edicion.Actualizar(false); Navigation.NavigateTo(RutaLista);
        }
        catch (ApiException error) { if (!_cerrado) { Limpiar(); _error = error.Message + " Consultá el estado actual; no se repetirá la baja automáticamente."; } }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _bajando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    private async void CambioSesion()
    {
        try { await InvokeAsync(async () => { if (_cerrado) return; _consulta?.Cancel(); Limpiar(); if (Sesion.Autenticada && Sesion.EmpresaActual?.EmpresaId != EmpresaId) Navigation.NavigateTo("/establecimientos"); else await CargarAsync(); StateHasChanged(); }); }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    public async ValueTask DisposeAsync()
    { _cerrado = true; Sesion.Cambio -= CambioSesion; if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); } await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false); }
}
