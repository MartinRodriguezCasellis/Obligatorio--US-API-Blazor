using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AplicacionBlazor.Components.Potreros;

public sealed record EstadoMapa(JsonElement? Geometria, bool Pendiente, bool Disponible);

internal sealed class MapaPotreroInterop(IJSRuntime js) : IAsyncDisposable
{
    private const string ModulePath = "./Components/Potreros/MapaPotrero.razor.js";
    private const string Create = "create";
    private const string Read = "readAndLock";
    private const string Unlock = "unlock";
    private const string Dispose = "dispose";
    private IJSObjectReference? _module;
    private IJSObjectReference? _map;
    private bool _disposed;

    public async Task InicializarAsync(ElementReference elemento, JsonElement? geometria, bool editable,
        Services.OpcionesMapa opciones, DotNetObjectReference<MapaPotrero> callback)
    {
        if (_disposed) return;
        IJSObjectReference? module = null, map = null;
        try
        {
            module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed) return;
            map = await module.InvokeAsync<IJSObjectReference>(Create, elemento, geometria, editable, opciones, callback);
            if (_disposed) return;
            _module = module; _map = map;
            module = null; map = null;
        }
        finally
        {
            await LiberarAsync(map, module);
        }
    }
    public async Task<EstadoMapa> LeerYBloquearAsync()
    {
        if (_map is null || _disposed) return new(null, false, false);
        await using var referencia = await _map.InvokeAsync<IJSStreamReference>(Read);
        await using var datos = await referencia.OpenReadStreamAsync(long.MaxValue);
        return await JsonSerializer.DeserializeAsync<EstadoMapa>(datos, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? new(null, false, false);
    }
    public async Task DesbloquearAsync() { if (_map is not null && !_disposed) await _map.InvokeVoidAsync(Unlock); }
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        await LiberarAsync(_map, _module);
        _map = null; _module = null;
    }
    private static async ValueTask LiberarAsync(IJSObjectReference? map, IJSObjectReference? module)
    {
        try
        {
            if (map is not null) { await map.InvokeVoidAsync(Dispose); await map.DisposeAsync(); }
            if (module is not null) await module.DisposeAsync();
        }
        catch (JSDisconnectedException) { }
    }
}
