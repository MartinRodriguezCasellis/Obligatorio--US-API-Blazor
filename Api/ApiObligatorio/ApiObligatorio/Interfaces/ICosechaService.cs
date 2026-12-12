using ApiObligatorio.DTOs.Cosecha;
namespace ApiObligatorio.Interfaces;

public interface ICosechaService
{
    Task<CosechaDto?> ObtenerAsync(int tareaId, CancellationToken ct);
    Task<(bool Creado, CosechaDto Dto)> PrepararAsync(int tareaId, PrepararCosechaDto dto, CancellationToken ct);
    Task FinalizarAsync(int tareaId, FinalizarCosechaDto dto, CancellationToken ct);
    Task DeclararPerdidaAsync(int campaniaId, int campaniaCultivoId, PerderCultivoDto dto, CancellationToken ct);
}
