using System.ComponentModel.DataAnnotations;
using ApiObligatorio.DTOs.Informe;
using ApiObligatorio.Exceptions;
using ApiObligatorio.Interfaces;
namespace ApiObligatorio.Services;

public sealed class CostosProduccionService(ICostosProduccionRepository repository,
    IHistoriaCampaniaRepository historia, IPermisosService permisos) : ICostosProduccionService
{
    public async Task<CostosProduccionDto> ConsultarAsync(int campaniaId, ConsultaCostosProduccionDto consulta, CancellationToken ct)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Campania, campaniaId, OperacionEmpresa.Leer, ct);
        Validator.ValidateObject(consulta, new ValidationContext(consulta), true);
        var contexto = await historia.ContextoAsync(campaniaId, ct) ?? throw new RecursoNoDisponibleException();
        var informe = await repository.ConsultarAsync(contexto, consulta, ct);
        return informe with
        {
            Cosechas = informe.Cosechas.Select(c => c with
            {
                RendimientoKgHa = c.ProduccionKg / c.SuperficieCosechadaHa
            }).ToList()
        };
    }
}
