using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Informe;

public sealed record ConsultaHistoriaDto
{
    [Required, RegularExpression("^(Eventos|Tareas|Jornadas|Insumos|Maquinarias)$")]
    public string Seccion { get; init; } = "Eventos";
    [Range(1, 1000000)] public int Pagina { get; init; } = 1;
    [Range(1, 100)] public int TamanoPagina { get; init; } = 25;
    [Range(1, int.MaxValue)] public int? EventoId { get; init; }
    [Range(1, int.MaxValue)] public int? TareaId { get; init; }
    public bool IncluirInvalidados { get; init; } = true;
}
public sealed record ReferenciaHistoriaDto(int Id, string Nombre, bool Activo);
public sealed record ContextoHistoriaDto(ReferenciaHistoriaDto Empresa, ReferenciaHistoriaDto Establecimiento,
    ReferenciaHistoriaDto Potrero, int CampaniaId, DateOnly FechaInicio, DateOnly? FechaFin, bool Activo);
public sealed record EventoHistoriaDto(int Id, ReferenciaHistoriaDto Tipo, string Categoria,
    ReferenciaHistoriaDto Autor, DateTimeOffset FechaHoraOcurrencia, string Descripcion, bool Activo);
public sealed record TareaHistoriaDto(int Id, int? EventoOrigenId, bool? EventoActivo,
    ReferenciaHistoriaDto Tipo, ReferenciaHistoriaDto Autor, ReferenciaHistoriaDto? Contratista,
    DateTimeOffset FechaHoraCreacion, string Descripcion, string Estado, bool Activo);
public sealed record JornadaHistoriaDto(int Id, int TareaId, bool TareaActiva,
    ReferenciaHistoriaDto RegistradaPor, ReferenciaHistoriaDto? RealizadaPor,
    DateTimeOffset FechaHoraRealizacion, decimal? SuperficieTrabajadaHa, string? Observaciones, bool Activo);
public sealed record InsumoHistoriaDto(int TareaId, bool TareaActiva, ReferenciaHistoriaDto Insumo,
    decimal Cantidad, string UnidadMedida, bool Activo);
public sealed record MaquinariaHistoriaDto(int TareaId, bool TareaActiva, ReferenciaHistoriaDto Maquinaria, bool Activo);
public sealed record HistoriaCampaniaDto(ContextoHistoriaDto Contexto, string Seccion, int Pagina, int TamanoPagina, int Total)
{
    public IReadOnlyList<EventoHistoriaDto> Eventos { get; init; } = [];
    public IReadOnlyList<TareaHistoriaDto> Tareas { get; init; } = [];
    public IReadOnlyList<JornadaHistoriaDto> Jornadas { get; init; } = [];
    public IReadOnlyList<InsumoHistoriaDto> Insumos { get; init; } = [];
    public IReadOnlyList<MaquinariaHistoriaDto> Maquinarias { get; init; } = [];
}
