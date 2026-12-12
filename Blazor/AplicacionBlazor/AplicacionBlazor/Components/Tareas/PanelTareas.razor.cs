using System.Net;
using AplicacionBlazor.DTOs.Campania;
using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.DTOs.Establecimiento;
using AplicacionBlazor.DTOs.Evento;
using AplicacionBlazor.DTOs.Potrero;
using AplicacionBlazor.DTOs.Tarea;
using AplicacionBlazor.DTOs.TipoTarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Tareas;

public partial class PanelTareas
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public int EstablecimientoId { get; set; }
    [Parameter] public int PotreroId { get; set; }
    [Parameter] public int CampaniaId { get; set; }
    [Parameter] public int? EventoId { get; set; }
    [Parameter] public int? TareaId { get; set; }
    [Parameter] public int? EvaluacionId { get; set; }
    [Parameter] public bool Crear { get; set; }
    [Parameter] public bool Editar { get; set; }
    private EstablecimientoDto? _establecimiento;
    private PotreroDto? _potrero;
    private CampaniaDto? _campania;
    private TareaDto? _tarea;
    private IReadOnlyList<TareaDto> _lista = [];
    private Dictionary<int, TipoTareaDto> _tipos = [];
    private Dictionary<int, ContratistaDto> _contratistas = [];
    private Dictionary<int, EventoDto> _eventos = [];
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando, _bajando, _confirmar, _cerrado;
    private string? _error;
    private int _version;
    private bool _gestionCostoActiva;
    private bool _gestionCosechaActiva;
    private void CostoEnEdicion(bool activa) => _gestionCostoActiva = activa;
    private void CosechaEnEdicion(bool activa) => _gestionCosechaActiva = activa;
    private string RutaCampania => $"/empresas/{EmpresaId}/establecimientos/{EstablecimientoId}/potreros/{PotreroId}/campanias/{CampaniaId}";
    private string RutaLista => RutaCampania + "/tareas";
    private string RutaOrigen => EventoId.HasValue ? $"{RutaCampania}/eventos/{EventoId}/tareas" : RutaLista;
    internal static bool Editable(TareaDto t, CampaniaDto c) => c.Activo && c.FechaFin is null && t.Activo && t.Estado == "Pendiente" && t.CostoTotal is null;
    internal static string Resumen(string texto) => texto.Length > 110 ? texto[..110] + "…" : texto;
    internal static string Etiqueta(EventoDto e) => $"{FechasEventos.Mostrar(e.FechaHoraOcurrencia)} · {Resumen(e.Descripcion)}";
    private string Autor(int id) => Sesion.Acceso?.Usuario is { } u && u.Id == id ? u.NombreCompleto : $"Usuario {id}";
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private Task EvaluacionCambiada(int? id)
    {
        if (EvaluacionId == id) return CargarAsync();
        Navigation.NavigateTo($"{RutaLista}/{TareaId}" + (id.HasValue ? $"/evaluaciones/{id}" : ""));
        return Task.CompletedTask;
    }
    private void Limpiar() { _establecimiento = null; _potrero = null; _campania = null; _tarea = null; _lista = []; _tipos = []; _contratistas = []; _eventos = []; _confirmar = false; _gestionCostoActiva = false; _gestionCosechaActiva = false; _version++; }
    private async Task CargarAsync()
    {
        if (_cerrado) return;
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token; var revision = Sesion.Revision;
        var empresa = EmpresaId; var establecimiento = EstablecimientoId; var potrero = PotreroId; var campaniaId = CampaniaId; var eventoId = EventoId; var tareaId = TareaId;
        Limpiar(); _error = null; _cargando = true;
        try
        {
            ContextoRecursos.Exigir(Sesion, empresa, revision);
            if (Crear && !Sesion.PuedeRegistrarTareas || Editar && !Sesion.PuedeCorregirTareas)
                throw new ApiException("No tenés permiso para esta operación de tareas.", HttpStatusCode.Forbidden);
            var padrePendiente = Establecimientos.ObtenerAsync(empresa, establecimiento, ct);
            var lotePendiente = Potreros.ObtenerAsync(empresa, establecimiento, potrero, ct);
            var campaniaPendiente = Campanias.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, ct);
            var eventoPendiente = eventoId.HasValue ? Eventos.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, eventoId.Value, ct) : Task.FromResult<EventoDto>(null!);
            var tareaPendiente = tareaId.HasValue ? Api.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, tareaId.Value, ct) : Task.FromResult<TareaDto>(null!);
            await Task.WhenAll(padrePendiente, lotePendiente, campaniaPendiente, eventoPendiente, tareaPendiente);
            var padre = await padrePendiente; var lote = await lotePendiente; var campania = await campaniaPendiente; var evento = await eventoPendiente; var tarea = await tareaPendiente;
            if (Crear && (!campania.Activo || campania.FechaFin.HasValue || evento is { Activo: false }) || Editar && (tarea is null || !Editable(tarea, campania)))
                throw new ApiException("La operación requiere campaña activa y abierta y, para corregir, tarea activa Pendiente sin costo informado. No se modifica el estado ni el cierre.", HttpStatusCode.Conflict);
            var lista = Crear || Editar || tareaId.HasValue ? [] : await Api.ListarAsync(empresa, establecimiento, potrero, campaniaId, eventoId, ct);
            var tipos = new Dictionary<int, TipoTareaDto>(); var contratistas = new Dictionary<int, ContratistaDto>(); var eventos = new Dictionary<int, EventoDto>();
            if (Crear || Editar)
            {
                foreach (var t in await Tipos.ListarAsync(ct)) if (t.Activo) tipos[t.Id] = t;
                foreach (var c in await Contratistas.ListarAsync(empresa, ct)) if (c.Activo) contratistas[c.Id] = c;
                foreach (var e in await Eventos.ListarAsync(empresa, establecimiento, potrero, campaniaId, ct)) if (e.Activo) eventos[e.Id] = e;
            }
            if (evento is not null) eventos[evento.Id] = evento;
            var nombres = new List<Task>();
            foreach (var t in tarea is not null ? new[] { tarea } : lista)
            {
                if (!tipos.ContainsKey(t.TipoTareaId)) { tipos[t.TipoTareaId] = null!; nombres.Add(CargarTipo(t.TipoTareaId)); }
                if (t.ContratistaId is { } c && !contratistas.ContainsKey(c)) { contratistas[c] = null!; nombres.Add(CargarContratista(c)); }
                if (t.EventoOrigenId is { } e && !eventos.ContainsKey(e)) { eventos[e] = null!; nombres.Add(CargarEvento(e)); }
            }
            await Task.WhenAll(nombres);
            async Task CargarTipo(int id) => tipos[id] = await Tipos.ObtenerAsync(id, ct);
            async Task CargarContratista(int id) => contratistas[id] = await Contratistas.ObtenerAsync(empresa, id, ct);
            async Task CargarEvento(int id) => eventos[id] = await Eventos.ObtenerAsync(empresa, establecimiento, potrero, campaniaId, id, ct);
            ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(Sesion, empresa, revision);
            _establecimiento = padre; _potrero = lote; _campania = campania; _tarea = tarea; _lista = lista; _tipos = tipos; _contratistas = contratistas; _eventos = eventos;
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private void Guardado(int id) => Navigation.NavigateTo($"{RutaLista}/{id}");
    private void Cancelar() => Navigation.NavigateTo(TareaId.HasValue ? $"{RutaLista}/{TareaId}" : RutaOrigen);
    private async Task BajarAsync()
    {
        if (_bajando || !_confirmar || _tarea is not { } t) return;
        _bajando = true; Edicion.Actualizar(false, true);
        try { await Api.DarDeBajaAsync(EmpresaId, EstablecimientoId, PotreroId, CampaniaId, t.Id, _vida.Token); Edicion.Actualizar(false); Navigation.NavigateTo(RutaLista); }
        catch (ApiException e) { if (!_cerrado) { Limpiar(); _error = e.Message + " Consultá el estado actual antes de otra operación; no se repetirá la baja automáticamente."; } }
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
