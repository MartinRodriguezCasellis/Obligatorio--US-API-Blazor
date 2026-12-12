using AplicacionBlazor.DTOs.Cosecha;
namespace AplicacionBlazor.Interfaces;
public interface ICosechasApiService
{
    Task<CosechaDto?> ObtenerAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, CancellationToken ct = default);
    Task PrepararAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, PrepararCosechaDto dto, CancellationToken ct = default);
    Task FinalizarAsync(int empresa, int establecimiento, int potrero, int campania, int tarea, FinalizarCosechaDto dto, CancellationToken ct = default);
    Task PerderAsync(int empresa, int establecimiento, int potrero, int campania, int cultivo, PerderCultivoDto dto, CancellationToken ct = default);
}
