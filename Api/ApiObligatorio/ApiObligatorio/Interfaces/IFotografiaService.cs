using ApiObligatorio.DTOs.Fotografia;
namespace ApiObligatorio.Interfaces;

public sealed record DescargaFotografia(Stream Contenido, string TipoContenido, string Nombre);
public interface IFotografiaService
{
    Task<FotografiaDto> CrearAsync(CrearFotografiaDto dto, CancellationToken ct);
    Task<IReadOnlyList<FotografiaDto>> ListarAsync(int empresaId, int? eventoId, int? ejecucionTareaId, bool incluirInactivas, CancellationToken ct);
    Task<FotografiaDto?> ObtenerAsync(int id, CancellationToken ct);
    Task<DescargaFotografia> DescargarAsync(int id, CancellationToken ct);
    Task<bool> DarDeBajaAsync(int id, CancellationToken ct);
}
