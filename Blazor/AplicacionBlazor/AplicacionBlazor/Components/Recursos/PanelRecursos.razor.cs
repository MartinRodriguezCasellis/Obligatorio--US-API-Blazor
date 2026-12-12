using System.Net;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Recursos;

public partial class PanelRecursos
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public string Recurso { get; set; } = "";
    [Parameter] public int? Id { get; set; }
    [Parameter] public string Modo { get; set; } = "";
    private string Titulo => Recurso switch { "contratistas" => "Contratistas", "insumos" => "Insumos", "maquinarias" => "Maquinaria", _ => "Recurso no disponible" };
    private string Ruta => $"/empresas/{EmpresaId}/recursos/{Recurso}";
    private IReadOnlyList<FichaRecurso> _lista = [];
    private FichaRecurso? _detalle;
    private readonly CancellationTokenSource _vida = new();
    private CancellationTokenSource? _consulta;
    private bool _cargando, _bajando, _confirmar, _cerrado;
    private int _version;
    private string? _error;
    protected override void OnInitialized() => Sesion.Cambio += CambioSesion;
    protected override Task OnParametersSetAsync() => CargarAsync();
    private async Task CargarAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose(); _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token; var recurso = Recurso; var id = Id; var empresa = EmpresaId; var revision = Sesion.Revision;
        _lista = []; _detalle = null; _error = null; _confirmar = false; _cargando = true; _version++;
        try
        {
            ContextoRecursos.Exigir(Sesion, empresa, revision, Modo is "nuevo" or "editar");
            if (recurso is not ("contratistas" or "insumos" or "maquinarias") || Modo is not ("" or "nuevo" or "editar") || (Modo == "editar" && !id.HasValue))
                throw ContextoRecursos.NoDisponible();
            FichaRecurso? detalle = null; IReadOnlyList<FichaRecurso> lista = [];
            if (id is { } n)
                detalle = recurso switch
                { "contratistas" => Ficha(await Contratistas.ObtenerAsync(empresa, n, ct)), "insumos" => Ficha(await Insumos.ObtenerAsync(empresa, n, ct)), _ => Ficha(await Maquinarias.ObtenerAsync(empresa, n, ct)) };
            else if (Modo != "nuevo")
                lista = recurso switch
                { "contratistas" => (await Contratistas.ListarAsync(empresa, ct)).Select(Ficha).ToList(), "insumos" => (await Insumos.ListarAsync(empresa, ct)).Select(Ficha).ToList(), _ => (await Maquinarias.ListarAsync(empresa, ct)).Select(Ficha).ToList() };
            if (!ct.IsCancellationRequested) { _detalle = detalle; _lista = lista; }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task BajarAsync()
    {
        if (_bajando || !_confirmar || _detalle is not { Activo: true } dato) return;
        _bajando = true; Edicion.Actualizar(false, true);
        try
        {
            switch (Recurso)
            {
                case "contratistas": await Contratistas.DarDeBajaAsync(EmpresaId, dato.Id, _vida.Token); break;
                case "insumos": await Insumos.DarDeBajaAsync(EmpresaId, dato.Id, _vida.Token); break;
                case "maquinarias": await Maquinarias.DarDeBajaAsync(EmpresaId, dato.Id, _vida.Token); break;
            }
            Edicion.Actualizar(false); Navigation.NavigateTo(Ruta);
        }
        catch (ApiException e) { if (!_cerrado) { _error = e.Message + " Consultá el estado actual antes de otra operación; no se repetirá la baja automáticamente."; _detalle = null; _confirmar = false; } }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _bajando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    private void GuardadoAsync(int id) => Navigation.NavigateTo($"{Ruta}/{id}");
    private void CancelarFormulario() => Navigation.NavigateTo(Id.HasValue ? $"{Ruta}/{Id}" : Ruta);
    private async void CambioSesion()
    {
        try
        {
            await InvokeAsync(async () =>
            {
                if (_cerrado) return;
                _consulta?.Cancel(); _lista = []; _detalle = null; _error = null; _confirmar = false; _version++;
                if (Sesion.Autenticada && Sesion.EmpresaActual?.EmpresaId != EmpresaId) Navigation.NavigateTo("/recursos");
                else await CargarAsync();
                StateHasChanged();
            });
        }
        catch (Exception e) { await DispatchExceptionAsync(e); }
    }
    private static FichaRecurso Ficha(DTOs.Contratista.ContratistaDto d) => new(d.Id, d.EmpresaId, d.NombreORazonSocial, d.Activo, DocumentoORut: d.DocumentoORut, Telefono: d.Telefono);
    private static FichaRecurso Ficha(DTOs.Insumo.InsumoDto d) => new(d.Id, d.EmpresaId, d.Nombre, d.Activo, UnidadMedida: d.UnidadMedida);
    private static FichaRecurso Ficha(DTOs.Maquinaria.MaquinariaDto d) => new(d.Id, d.EmpresaId, d.Nombre, d.Activo, Identificacion: d.Identificacion);
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; Sesion.Cambio -= CambioSesion;
        if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false);
    }
}
