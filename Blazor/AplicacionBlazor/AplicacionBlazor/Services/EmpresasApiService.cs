using System.Net;
using AplicacionBlazor.DTOs.Empresa;
using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;

namespace AplicacionBlazor.Services;

public sealed class EmpresasApiService(HttpClient http, SesionWeb sesion) : IEmpresasApiService
{
    public async Task<IReadOnlyList<EmpresaDto>> ListarAsync(CancellationToken ct = default)
    {
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, "api/empresas");
        return await RespuestaApi.EnviarAsync<List<EmpresaDto>>(http, solicitud, sesion, ct);
    }
    public async Task<EmpresaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        ExigirId(id);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"api/empresas/{id}");
        var dato = await RespuestaApi.EnviarAsync<EmpresaDto>(http, solicitud, sesion, ct);
        if (dato.Id != id) throw new ApiException("La empresa no está disponible.", HttpStatusCode.NotFound);
        return dato;
    }
    public async Task<EmpresaDto> CrearAsync(CrearEmpresaDto dto, CancellationToken ct = default)
    {
        ExigirPermiso(sesion.PuedeAdministrarEmpresas);
        using var solicitud = new HttpRequestMessage(HttpMethod.Post, "api/empresas") { Content = JsonContent.Create(dto) };
        var dato = await RespuestaApi.EnviarAsync<EmpresaDto>(http, solicitud, sesion, ct, escritura: true);
        if (dato.Id <= 0) throw new ApiException("No se pudo confirmar el alta. Consultá las empresas antes de guardar otra vez.", resultadoIncierto: true);
        return dato;
    }
    public async Task ActualizarAsync(int id, ActualizarEmpresaDto dto, CancellationToken ct = default)
    {
        ExigirId(id); ExigirPermiso(sesion.PuedeEditarEmpresa(id));
        using var solicitud = new HttpRequestMessage(HttpMethod.Put, $"api/empresas/{id}") { Content = JsonContent.Create(dto) };
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    public async Task DarDeBajaAsync(int id, CancellationToken ct = default)
    {
        ExigirId(id); ExigirPermiso(sesion.PuedeAdministrarEmpresas);
        using var solicitud = new HttpRequestMessage(HttpMethod.Delete, $"api/empresas/{id}");
        await RespuestaApi.EnviarSinContenidoAsync(http, solicitud, sesion, ct);
    }
    private void ExigirPermiso(bool permitido)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (!permitido) throw new ApiException("No tenés permiso para administrar esta empresa.", HttpStatusCode.Forbidden);
    }
    private static void ExigirId(int id)
    { if (id <= 0) throw new ApiException("La empresa no está disponible.", HttpStatusCode.NotFound); }
}
