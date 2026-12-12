using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
namespace ApiObligatorio.Services;

public sealed class HistoriaCampaniaService(IHistoriaCampaniaRepository repository, IPermisosService permisos)
    : IHistoriaCampaniaService
{
    public async Task<HistoriaCampaniaDto> ConsultarAsync(int campaniaId, ConsultaHistoriaDto consulta, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campaniaId, OperacionEmpresa.Leer, ct);
        Validator.ValidateObject(consulta, new ValidationContext(consulta), true);
        var contexto = await repository.ContextoAsync(campaniaId, ct) ?? throw new RecursoNoDisponibleException();
        if (consulta.EventoId is int evento && !await repository.ContieneEventoAsync(campaniaId, evento, ct))
            throw new RecursoNoDisponibleException();
        if (consulta.TareaId is int tarea && !await repository.ContieneTareaAsync(campaniaId, tarea, consulta.EventoId, ct))
            throw new RecursoNoDisponibleException();
        return await repository.ConsultarAsync(contexto, consulta, ct);
    }
}
