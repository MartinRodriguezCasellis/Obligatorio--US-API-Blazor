using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
namespace ApiObligatorio.Services;

public sealed class ProblemasTratamientosService(IProblemasTratamientosRepository repository, IPermisosService permisos)
    : IProblemasTratamientosService
{
    private static readonly TimeZoneInfo Uruguay = TimeZoneInfo.FindSystemTimeZoneById("America/Montevideo");

    public async Task<ProblemasTratamientosDto> ConsultarAsync(int empresaId, ConsultaProblemasTratamientosDto consulta, CancellationToken ct)
    {
        await permisos.ExigirEmpresaAsync(empresaId, OperacionEmpresa.Leer, ct);
        Validator.ValidateObject(consulta, new ValidationContext(consulta), true);
        var contexto = await repository.ContextoAsync(empresaId, consulta, ct) ?? throw new RecursoNoDisponibleException();
        DateTime inicio, fin, corte;
        try
        {
            inicio = InicioDiaUtc(contexto.Desde);
            fin = InicioDiaUtc(contexto.Hasta.AddDays(1));
            corte = InicioDiaUtc(contexto.Corte.AddDays(1));
        }
        catch (ArgumentException)
        { throw new ValidationException("Las fechas deben permitir representar sus límites en UTC."); }
        if (consulta.TareaReferenciaId is { } referencia &&
            !await repository.ContieneTratamientoAsync(contexto, inicio, fin, corte, referencia, ct))
            throw new RecursoNoDisponibleException();
        var informe = await repository.ConsultarAsync(contexto, consulta, inicio, fin, corte, ct);
        return informe with
        {
            Tareas = informe.Tareas.Select(t => t with
            {
                SegundosHastaComprobacion = Segundos(t.Ejecucion, t.Evaluacion),
                SegundosHastaPrimeraSolucion = Segundos(t.Ejecucion, t.PrimeraSolucion)
            }).ToList()
        };
    }

    private static long? Segundos(DateTimeOffset ejecucion, ComprobacionTratamientoDto? evaluacion) =>
        evaluacion is null ? null : (evaluacion.Fecha - ejecucion).Ticks / TimeSpan.TicksPerSecond;

    private static DateTime InicioDiaUtc(DateOnly fecha)
    {
        var local = fecha.ToDateTime(TimeOnly.MinValue);
        while (Uruguay.IsInvalidTime(local)) local = local.AddMinutes(1);
        if (Uruguay.IsAmbiguousTime(local))
            return new DateTimeOffset(local, Uruguay.GetAmbiguousTimeOffsets(local).Max()).UtcDateTime;
        return TimeZoneInfo.ConvertTimeToUtc(local, Uruguay);
    }
}
