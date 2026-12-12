using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Informe;

public sealed record ConsultaCostosProduccionDto
{
    [Required, RegularExpression("^(Tareas|Cosechas|Cultivos)$")]
    public string Seccion { get; init; } = "Tareas";
    [Range(1, 1000000)] public int Pagina { get; init; } = 1;
    [Range(1, 100)] public int TamanoPagina { get; init; } = 25;
}

public sealed record ResumenCostosProduccionDto(int TareasValidas, int TareasCostoConocido,
    int TareasCostoDesconocido, decimal SubtotalCostosConocidosUyu, int CosechasConsolidadas,
    decimal SumaFisicaProduccionKg, int CultivosEnCurso, int CultivosCosechados, int CultivosPerdidos);

public sealed record TareaCostoDto(int Id, string Descripcion, ReferenciaHistoriaDto Tipo,
    ReferenciaHistoriaDto? Contratista, string Estado, decimal? CostoTotal);

public sealed record CosechaProduccionDto(int TareaId, string DescripcionTarea, int CampaniaCultivoId,
    bool CampaniaCultivoActivo, ReferenciaHistoriaDto Cultivo, string Destino,
    decimal ProduccionKg, decimal SuperficieCosechadaHa)
{
    public decimal RendimientoKgHa { get; init; }
}

public sealed record CultivoProduccionDto(int CampaniaCultivoId, ReferenciaHistoriaDto Cultivo,
    string Estado, DateOnly? FechaFin, string? Observaciones);

public sealed record CostosProduccionDto(ContextoHistoriaDto Contexto, ResumenCostosProduccionDto Resumen,
    string Seccion, int Pagina, int TamanoPagina, int Total)
{
    public IReadOnlyList<TareaCostoDto> Tareas { get; init; } = [];
    public IReadOnlyList<CosechaProduccionDto> Cosechas { get; init; } = [];
    public IReadOnlyList<CultivoProduccionDto> Cultivos { get; init; } = [];
}
