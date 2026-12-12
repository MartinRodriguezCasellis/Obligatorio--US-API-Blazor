using ApiObligatorio.DTOs.Empresa;

namespace ApiObligatorio.Interfaces;

public interface IEmpresaService
{
    Task<IReadOnlyList<EmpresaDto>> ListarAsync(CancellationToken cancellationToken);
    Task<EmpresaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<EmpresaDto> CrearAsync(CrearEmpresaDto dto, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int id, ActualizarEmpresaDto dto, CancellationToken cancellationToken);
    Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken);
}
