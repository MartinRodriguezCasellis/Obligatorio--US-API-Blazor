using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AplicacionBlazor.Components.Tareas;

public sealed record PuntoTarea(decimal Latitud, decimal Longitud);

internal sealed class MapaPuntoInterop(IJSRuntime js) : IAsyncDisposable
{
    private const string Modulo = "./Components/Tareas/MapaPunto.razor.js", Crear = "create", Actualizar = "update", Liberar = "dispose";
    private IJSObjectReference? _module, _map;
    private bool _cerrado;
    public async Task InicializarAsync(ElementReference elemento, JsonElement? poligono, Services.OpcionesMapa opciones, DotNetObjectReference<MapaPunto> callback)
    {
        if (_cerrado) return;
        IJSObjectReference? module = null, map = null;
        try
        {
            module = await js.InvokeAsync<IJSObjectReference>("import", Modulo);
            if (_cerrado) return;
            map = await module.InvokeAsync<IJSObjectReference>(Crear, elemento, poligono, opciones, callback);
            if (_cerrado) return;
            _module = module; _map = map; module = null; map = null;
        }
        finally { await LimpiarAsync(map, module); }
    }
    public async Task ActualizarAsync(decimal? latitud, decimal? longitud, bool editable)
    { if (!_cerrado && _map is not null) await _map.InvokeVoidAsync(Actualizar, latitud, longitud, editable); }
    public async ValueTask DisposeAsync()
    { if (_cerrado) return; _cerrado = true; await LimpiarAsync(_map, _module); _map = null; _module = null; }
    private static async ValueTask LimpiarAsync(IJSObjectReference? map, IJSObjectReference? module)
    {
        try { if (map is not null) { await map.InvokeVoidAsync(Liberar); await map.DisposeAsync(); } if (module is not null) await module.DisposeAsync(); }
        catch (JSDisconnectedException) { }
    }
}
