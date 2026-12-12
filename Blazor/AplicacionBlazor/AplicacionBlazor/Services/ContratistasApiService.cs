using AplicacionBlazor.DTOs.Contratista;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class ContratistasApiService(HttpClient http, SesionWeb sesion) : IContratistasApiService
{
    private const string Ruta = "api/contratistas";
    public async Task<IReadOnlyList<ContratistaDto>> ListarAsync(int empresaId, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ContextoRecursos.Exigir(sesion, empresaId, revision);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"{Ruta}?empresaId={empresaId}");
        var datos = await RespuestaApi.EnviarAsync<List<ContratistaDto>>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresaId, revision);
        if (datos.Any(d => d is null || d.Id <= 0 || d.EmpresaId != empresaId || !d.Activo) || datos.Select(d => d.Id).Distinct().Count() != datos.Count)
            throw ContextoRecursos.NoDisponible();
        return datos;
    }
    public async Task<ContratistaDto> ObtenerAsync(int empresaId, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ContextoRecursos.Exigir(sesion, empresaId, revision);
        if (id <= 0) throw ContextoRecursos.NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"{Ruta}/{id}");
        var dato = await RespuestaApi.EnviarAsync<ContratistaDto>(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresaId, revision);
        if (dato.Id != id || dato.EmpresaId != empresaId) throw ContextoRecursos.NoDisponible();
        return dato;
    }
    public async Task<ContratistaDto> CrearAsync(int empresaId, CrearContratistaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        if (dto.EmpresaId != empresaId) throw ContextoRecursos.NoDisponible();
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, Ruta) { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<ContratistaDto>(http, solicitud, sesion, ct, escritura: true);
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        if (dato.Id <= 0 || dato.EmpresaId != empresaId || !dato.Activo)
            throw new ApiException("No se pudo confirmar el alta. Consultá el listado antes de otra escritura.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int empresaId, int id, ActualizarContratistaDto dto, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        await ObtenerAsync(empresaId, id, ct);
        ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"{Ruta}/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
    }
    public async Task DarDeBajaAsync(int empresaId, int id, CancellationToken ct = default)
    {
        var revision = sesion.Revision; ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        await ObtenerAsync(empresaId, id, ct);
        ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"{Ruta}/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
        ct.ThrowIfCancellationRequested(); ContextoRecursos.Exigir(sesion, empresaId, revision, gestionar: true);
    }
}
