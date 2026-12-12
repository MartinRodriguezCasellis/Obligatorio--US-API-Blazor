using System.Net;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;

namespace AplicacionBlazor.Components.Catalogos;

public partial class PanelCatalogo
{
    [Parameter] public string Catalogo { get; set; } = "";
    [Parameter] public int? Id { get; set; }
    private string Titulo => Catalogo switch { "cultivos" => "Cultivos", "tipos-evento" => "Tipos de evento", "tipos-tarea" => "Tipos de tarea", _ => "Catálogo no disponible" };
    private string Ruta => $"/catalogos/{Catalogo}";
    private IReadOnlyList<RegistroCatalogo> _lista = [];
    private RegistroCatalogo? _detalle;
    private CancellationTokenSource? _consulta;
    private readonly CancellationTokenSource _vida = new();
    private bool _cargando, _confirmar, _bajando, _cerrado;
    private string? _error;

    protected override Task OnParametersSetAsync() => CargarAsync();
    private async Task CargarAsync()
    {
        _consulta?.Cancel(); _consulta?.Dispose();
        _consulta = CancellationTokenSource.CreateLinkedTokenSource(_vida.Token);
        var ct = _consulta.Token;
        var catalogo = Catalogo; var registroId = Id;
        _lista = []; _detalle = null; _error = null; _confirmar = false; _cargando = true;
        try
        {
            RegistroCatalogo? detalle = null;
            IReadOnlyList<RegistroCatalogo> lista = [];
            if (registroId is { } id)
                detalle = catalogo switch
                {
                    "cultivos" => Ficha(await Cultivos.ObtenerAsync(id, ct)),
                    "tipos-evento" => Ficha(await TiposEvento.ObtenerAsync(id, ct)),
                    "tipos-tarea" => Ficha(await TiposTarea.ObtenerAsync(id, ct)),
                    _ => throw NoDisponible()
                };
            else
                lista = catalogo switch
                {
                    "cultivos" => (await Cultivos.ListarAsync(ct)).Select(Ficha).ToList(),
                    "tipos-evento" => (await TiposEvento.ListarAsync(ct)).Select(Ficha).ToList(),
                    "tipos-tarea" => (await TiposTarea.ListarAsync(ct)).Select(Ficha).ToList(),
                    _ => throw NoDisponible()
                };
            if (!ct.IsCancellationRequested) { _detalle = detalle; _lista = lista; }
        }
        catch (ApiException e) { if (!ct.IsCancellationRequested) _error = e.Message; }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally { if (!ct.IsCancellationRequested) _cargando = false; }
    }
    private async Task DarDeBajaAsync()
    {
        if (_bajando || !_confirmar || _detalle is not { Activo: true } dato) return;
        _bajando = true; Edicion.Actualizar(false, true);
        try
        {
            switch (Catalogo)
            {
                case "cultivos": await Cultivos.DarDeBajaAsync(dato.Id, _vida.Token); break;
                case "tipos-evento": await TiposEvento.DarDeBajaAsync(dato.Id, _vida.Token); break;
                case "tipos-tarea": await TiposTarea.DarDeBajaAsync(dato.Id, _vida.Token); break;
                default: throw NoDisponible();
            }
            Edicion.Actualizar(false); Navigation.NavigateTo(Ruta);
        }
        catch (ApiException e) { _error = e.Message + " Consultá el estado actual; no se repetirá la baja automáticamente."; _detalle = null; _confirmar = false; }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _bajando = false; if (!_cerrado) Edicion.Actualizar(false); }
    }
    internal static RegistroCatalogo Ficha(DTOs.Cultivo.CultivoDto d) => new(d.Id, d.Nombre, d.Activo);
    internal static RegistroCatalogo Ficha(DTOs.TipoEvento.TipoEventoDto d) => new(d.Id, d.Nombre, d.Activo, Categoria: d.Categoria);
    internal static RegistroCatalogo Ficha(DTOs.TipoTarea.TipoTareaDto d) => new(d.Id, d.Nombre, d.Activo, Codigo: d.Codigo);
    private static ApiException NoDisponible() => new("El catálogo o registro no está disponible.", HttpStatusCode.NotFound);
    public async ValueTask DisposeAsync()
    {
        _cerrado = true;
        if (_consulta is not null) { await _consulta.CancelAsync(); _consulta.Dispose(); }
        await _vida.CancelAsync(); _vida.Dispose(); Edicion.Actualizar(false);
    }
}
