using System.Net;
using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.DTOs.Insumo;
using AplicacionBlazor.DTOs.Maquinaria;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AplicacionBlazor.Components.Recursos;

public partial class FormularioRecurso
{
    [Parameter] public int EmpresaId { get; set; }
    [Parameter] public string Recurso { get; set; } = "";
    [Parameter] public FichaRecurso? Original { get; set; }
    [Parameter] public EventCallback<int> OnGuardado { get; set; }
    [Parameter] public EventCallback OnCancelar { get; set; }
    private object _datos = null!;
    private EditContext _contexto = null!;
    private ValidationMessageStore _errores = null!;
    private readonly CancellationTokenSource _vida = new();
    private bool _guardando, _bloqueado, _confirmar, _cerrado;
    private string? _error;
    protected override void OnInitialized()
    {
        _datos = Recurso switch
        {
            "contratistas" => Original is null ? new CrearContratistaDto { EmpresaId = EmpresaId } : new ActualizarContratistaDto(),
            "insumos" => Original is null ? new CrearInsumoDto { EmpresaId = EmpresaId } : new ActualizarInsumoDto(),
            _ => Original is null ? new CrearMaquinariaDto { EmpresaId = EmpresaId } : new ActualizarMaquinariaDto()
        };
        if (Original is { } d)
            switch (_datos)
            {
                case ActualizarContratistaDto x: x.NombreORazonSocial = d.Nombre; x.DocumentoORut = d.DocumentoORut; x.Telefono = d.Telefono; break;
                case ActualizarInsumoDto x: x.Nombre = d.Nombre; x.UnidadMedida = d.UnidadMedida!; break;
                case ActualizarMaquinariaDto x: x.Nombre = d.Nombre; x.Identificacion = d.Identificacion; break;
            }
        _contexto = new(_datos); _errores = new(_contexto);
        _contexto.OnFieldChanged += Modificado; _contexto.OnValidationRequested += LimpiarErrores;
    }
    private void Modificado(object? s, FieldChangedEventArgs e) { _errores.Clear(e.FieldIdentifier); Edicion.Actualizar(_contexto.IsModified(), _guardando); }
    private void LimpiarErrores(object? s, ValidationRequestedEventArgs e) => _errores.Clear();
    private async Task GuardarAsync()
    {
        if (_guardando || _bloqueado || _confirmar) return;
        if (!Sesion.PuedeGestionarRecursos) { _error = "Solo AG/AE autorizados pueden gestionar recursos de esta empresa."; return; }
        _guardando = true; _error = null; Edicion.Actualizar(_contexto.IsModified(), true);
        try
        {
            var id = Original?.Id ?? 0;
            switch (_datos)
            {
                case CrearContratistaDto d: id = (await Contratistas.CrearAsync(EmpresaId, d, _vida.Token)).Id; break;
                case CrearInsumoDto d: id = (await Insumos.CrearAsync(EmpresaId, d, _vida.Token)).Id; break;
                case CrearMaquinariaDto d: id = (await Maquinarias.CrearAsync(EmpresaId, d, _vida.Token)).Id; break;
                case ActualizarContratistaDto d: await Contratistas.ActualizarAsync(EmpresaId, id, d, _vida.Token); break;
                case ActualizarInsumoDto d: await Insumos.ActualizarAsync(EmpresaId, id, d, _vida.Token); break;
                case ActualizarMaquinariaDto d: await Maquinarias.ActualizarAsync(EmpresaId, id, d, _vida.Token); break;
            }
            _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnGuardado.InvokeAsync(id);
        }
        catch (ApiException e)
        {
            if (_cerrado) return;
            _error = e.Message;
            _bloqueado = e.ResultadoIncierto || e.Estado is HttpStatusCode.Conflict or HttpStatusCode.Forbidden or HttpStatusCode.NotFound;
            if (_bloqueado) _error += " Consultá el estado actual antes de otra escritura; no se repetirá automáticamente.";
            foreach (var campo in e.Errores) _errores.Add(_contexto.Field(campo.Key), campo.Value);
            _contexto.NotifyValidationStateChanged();
        }
        catch (OperationCanceledException) when (_vida.IsCancellationRequested) { }
        finally { _guardando = false; if (!_cerrado) Edicion.Actualizar(_contexto.IsModified()); }
    }
    private async Task CancelarAsync() { if (_guardando) return; if (_contexto.IsModified() && !_bloqueado) _confirmar = true; else await DescartarAsync(); }
    private async Task DescartarAsync() { _contexto.MarkAsUnmodified(); Edicion.Actualizar(false); await OnCancelar.InvokeAsync(); }
    public async ValueTask DisposeAsync()
    {
        _cerrado = true; await _vida.CancelAsync(); _vida.Dispose();
        _contexto.OnFieldChanged -= Modificado; _contexto.OnValidationRequested -= LimpiarErrores; Edicion.Actualizar(false);
    }
}
