using System.Net;
using AplicacionBlazor.DTOs.Catalogos;
using AplicacionBlazor.DTOs.Cultivo;
using AplicacionBlazor.DTOs.TipoEvento;
using AplicacionBlazor.DTOs.TipoTarea;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Catalogos;

public partial class FormularioCatalogo
{
    [Parameter] public string Catalogo { get; set; } = "";
    [Parameter] public RegistroCatalogo? Original { get; set; }
    [Parameter] public bool Categoria { get; set; }
    [Parameter] public EventCallback<int> OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private static readonly string[] Categorias = ["Maleza", "Plaga", "Enfermedad", "Climatico", "Otro"];
    private DatosNombreCatalogoDto _nombre = null!;
    private CorregirCategoriaTipoEventoDto _categoria = new();
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private readonly CancellationTokenSource _vida = new();
    private bool _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    protected override void OnInitialized()
    {
        _nombre = (Catalogo, Original is null) switch
        {
            ("cultivos", true) => new CrearCultivoDto(),
            ("cultivos", false) => new ActualizarCultivoDto(),
            ("tipos-evento", true) => new CrearTipoEventoDto(),
            ("tipos-evento", false) => new ActualizarTipoEventoDto(),
            ("tipos-tarea", true) => new CrearTipoTareaDto(),
            _ => new ActualizarTipoTareaDto()
        };
        _nombre.Nombre = Original?.Nombre ?? "";
        _categoria.Categoria = Original?.Categoria ?? "";
        _contexto = new(Categoria ? _categoria : _nombre);
        _errores = new(_contexto);
        _contexto.OnFieldChanged += Modificado;
        _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void Modificado(object? sender, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? sender, ValidationRequestedEventArgs e) => _errores.Clear();
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _confirmar) return;
        if (!Sesion.PuedeGestionarCatalogos) { _error = "Solo AdministradorGeneral puede administrar catálogos comunes."; return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            var id = Original?.Id ?? 0;
            if (Categoria) await TiposEvento.CorregirCategoriaAsync(id, _categoria, _vida.Token);
            else if (Original is null)
                id = _nombre switch
                {
                    CrearCultivoDto d => (await Cultivos.CrearAsync(d, _vida.Token)).Id,
                    CrearTipoEventoDto d => (await TiposEvento.CrearAsync(d, _vida.Token)).Id,
                    CrearTipoTareaDto d => (await TiposTarea.CrearAsync(d, _vida.Token)).Id,
                    _ => throw new InvalidOperationException("Contrato de alta no disponible.")
                };
            else
                switch (_nombre)
                {
                    case ActualizarCultivoDto d: await Cultivos.ActualizarAsync(id, d, _vida.Token); break;
                    case ActualizarTipoEventoDto d: await TiposEvento.ActualizarAsync(id, d, _vida.Token); break;
                    case ActualizarTipoTareaDto d: await TiposTarea.ActualizarAsync(id, d, _vida.Token); break;
                }
            _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnGuardado.InvokeAsync(id);
        }
        catch (ApiException e)
        {
            _error = e.Message;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " Consultá el estado actual antes de volver a intentar; no se repetirá la escritura automáticamente.";
            foreach (var campo in e.Errores) _errores.Add(_contexto.Field(campo.Key), campo.Value);
            _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync() { _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    { _cerrado = true; await _vida.CancelAsync(); _vida.Dispose(); _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false); }
}
