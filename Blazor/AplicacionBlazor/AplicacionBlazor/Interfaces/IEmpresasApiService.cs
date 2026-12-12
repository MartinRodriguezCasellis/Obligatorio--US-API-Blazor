using AplicacionBlazor.DTOs.Empresa;

namespace AplicacionBlazor.Interfaces;

public interface IEmpresasApiService
{
    Task<IReadOnlyList<EmpresaDto>> ListarAsync(CancellationToken ct = default);
    Task<EmpresaDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<EmpresaDto> CrearAsync(CrearEmpresaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarEmpresaDto dto, CancellationToken ct = default);
    Task DarDeBajaAsync(int id, CancellationToken ct = default);
}
