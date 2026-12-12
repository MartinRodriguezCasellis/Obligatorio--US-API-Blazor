using System.Net;
using AplicacionBlazor.DTOs.Responsable;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class ResponsablesApiService(HttpClient http, SesionWeb sesion,
    IEstablecimientosApiService establecimientos) : IResponsablesApiService
{
    private void Exigir(int empresa, long revision, CancellationToken ct, bool gestionar = false)
    {
        ct.ThrowIfCancellationRequested();
        ContextoRecursos.Exigir(sesion, empresa, revision);
        if (gestionar && !sesion.PuedeGestionarEstablecimientos)
            throw new ApiException("Solo AG/AE autorizados pueden gestionar responsabilidades.", HttpStatusCode.Forbidden);
    }
    private async Task ValidarPadreAsync(int empresa, int establecimiento, long revision, CancellationToken ct, bool gestionar = false)
    {
        Exigir(empresa, revision, ct, gestionar);
        await establecimientos.ObtenerAsync(empresa, establecimiento, ct);
        Exigir(empresa, revision, ct, gestionar);
    }
    private static string Ruta(int id) => $"api/establecimientos/{id}/responsables";
    public async Task<IReadOnlyList<ResponsableDto>> ListarAsync(int empresaId, int establecimientoId, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ValidarPadreAsync(empresaId, establecimientoId, revision, ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, Ruta(establecimientoId));
        var lista = await RespuestaApi.EnviarAsync<List<ResponsableDto>>(http, solicitud, sesion, ct);
        Exigir(empresaId, revision, ct);
        if (lista.Any(r => r is null || r.UsuarioId <= 0) || lista.Select(r => r.UsuarioId).Distinct().Count() != lista.Count)
            throw new ApiException("La API devolvió una lista de responsables que no se pudo confirmar.");
        return lista;
    }
    public async Task<IReadOnlyList<ResponsableDisponibleDto>> ListarDisponiblesAsync(int empresaId, int establecimientoId, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ValidarPadreAsync(empresaId, establecimientoId, revision, ct, true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, Ruta(establecimientoId) + "-disponibles");
        var lista = await RespuestaApi.EnviarAsync<List<ResponsableDisponibleDto>>(http, solicitud, sesion, ct);
        Exigir(empresaId, revision, ct, true);
        if (lista.Any(r => r is null || r.UsuarioId <= 0) || lista.Select(r => r.UsuarioId).Distinct().Count() != lista.Count)
            throw new ApiException("La API devolvió un selector que no se pudo confirmar.");
        return lista;
    }
    public async Task<AsignacionResponsableDto> AsignarAsync(int empresaId, int establecimientoId, AsignarResponsableDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ValidarPadreAsync(empresaId, establecimientoId, revision, ct, true);
        if (dto.UsuarioId <= 0) throw new ApiException("Seleccioná un usuario válido.", HttpStatusCode.BadRequest);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, Ruta(establecimientoId)) { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<AsignacionResponsableDto>(http, solicitud, sesion, ct, escritura: true);
        Exigir(empresaId, revision, ct, true);
        if (dato.UsuarioId != dto.UsuarioId || dato.Resultado is not ("Creada" or "Reactivada" or "YaActiva"))
            throw new ApiException("No se pudo confirmar la asignación. Consultá el estado actual antes de guardar otra vez.", resultadoIncierto: true);
        return dato;
    }
    public async Task RetirarAsync(int empresaId, int establecimientoId, int usuarioId, CancellationToken ct = default)
    {
        var revision = sesion.Revision;
        await ValidarPadreAsync(empresaId, establecimientoId, revision, ct, true);
        if (usuarioId <= 0) throw new ApiException("El responsable no está disponible.", HttpStatusCode.NotFound);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"{Ruta(establecimientoId)}/{usuarioId}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        Exigir(empresaId, revision, ct, true);
    }
}
