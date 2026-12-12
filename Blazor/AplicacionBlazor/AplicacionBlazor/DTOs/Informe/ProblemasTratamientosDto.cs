using System.ComponentModel.DataAnnotations;
namespace AplicacionBlazor.DTOs.Informe;

public sealed record ConsultaProblemasTratamientosDto : IValidatableObject
{
    [Required(ErrorMessage = "Indicá la fecha desde.")] public DateOnly? Desde { get; set; }
    [Required(ErrorMessage = "Indicá la fecha hasta.")] public DateOnly? Hasta { get; set; }
    [Required(ErrorMessage = "Indicá la fecha de corte.")] public DateOnly? Corte { get; set; }
    [Range(1, int.MaxValue)] public int? EstablecimientoId { get; set; }
    [Range(1, int.MaxValue)] public int? PotreroId { get; set; }
    [Required, RegularExpression("^(Frecuencias|Tratamientos|Tareas)$")]
    public string Seccion { get; set; } = "Frecuencias";
    [Range(1, int.MaxValue)] public int? TareaReferenciaId { get; set; }
    [Range(1, 1000000)] public int Pagina { get; set; } = 1;
    [Range(1, 100)] public int TamanoPagina { get; set; } = 25;

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Desde > Hasta) yield return new("Desde no puede ser posterior a Hasta.", [nameof(Desde)]);
        if (Corte < Hasta) yield return new("Corte debe ser igual o posterior a Hasta.", [nameof(Corte)]);
        if (Hasta == DateOnly.MaxValue || Corte == DateOnly.MaxValue)
            yield return new("La fecha final debe permitir representar el comienzo del día siguiente en UTC.", [nameof(Hasta), nameof(Corte)]);
        if (TareaReferenciaId.HasValue && Seccion != "Tareas")
            yield return new("TareaReferenciaId se utiliza solamente en la sección Tareas.", [nameof(TareaReferenciaId)]);
    }
}

public sealed record ContextoProblemasDto(ReferenciaHistoriaDto Empresa, ReferenciaHistoriaDto? Establecimiento,
    ReferenciaHistoriaDto? Potrero, DateOnly Desde, DateOnly Hasta, DateOnly Corte)
{
    public string ZonaHoraria => "America/Montevideo";
}

public sealed record ResultadosTratamientosDto(int Total, int Resueltos, int Parciales, int NoResueltos,
    int NoConcluyentes, int SinEvaluar);

public sealed record ResumenProblemasDto(int Eventos, ResultadosTratamientosDto Tratamientos);

public sealed record FrecuenciaProblemaDto(ReferenciaHistoriaDto Establecimiento, ReferenciaHistoriaDto Potrero,
    ReferenciaHistoriaDto Problema, string Categoria, int Eventos);

public sealed record GrupoTratamientosDto(int TareaReferenciaId, ReferenciaHistoriaDto Problema, string Categoria,
    ReferenciaHistoriaDto TipoTarea, IReadOnlyList<ReferenciaHistoriaDto> Insumos, ResultadosTratamientosDto Resultados)
{
    public bool SinInsumos => Insumos.Count == 0;
}

public sealed record InsumoTratamientoDto(ReferenciaHistoriaDto Insumo, decimal Cantidad, string UnidadMedida);

public sealed record ComprobacionTratamientoDto(int Id, DateTimeOffset Fecha, string Resultado, ReferenciaHistoriaDto Autor);

public sealed record TareaTratamientoDto(int Id, string Descripcion, ContextoHistoriaDto Contexto, int EventoId,
    DateTimeOffset Ocurrencia, ReferenciaHistoriaDto Problema, ReferenciaHistoriaDto TipoTarea,
    DateTimeOffset Ejecucion, IReadOnlyList<InsumoTratamientoDto> Insumos,
    ComprobacionTratamientoDto? Evaluacion, ComprobacionTratamientoDto? PrimeraSolucion)
{
    public long? SegundosHastaComprobacion { get; init; }
    public long? SegundosHastaPrimeraSolucion { get; init; }
}

public sealed record ProblemasTratamientosDto(ContextoProblemasDto Contexto, ResumenProblemasDto Resumen,
    string Seccion, int Pagina, int TamanoPagina, int Total)
{
    public IReadOnlyList<FrecuenciaProblemaDto> Frecuencias { get; init; } = [];
    public IReadOnlyList<GrupoTratamientosDto> Tratamientos { get; init; } = [];
    public IReadOnlyList<TareaTratamientoDto> Tareas { get; init; } = [];
}
