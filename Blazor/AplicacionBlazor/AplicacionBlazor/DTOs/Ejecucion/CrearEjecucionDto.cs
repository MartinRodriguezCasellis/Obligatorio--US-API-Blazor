using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AplicacionBlazor.DTOs.RecursosTarea;

namespace AplicacionBlazor.DTOs.Ejecucion;

public sealed class CrearEjecucionDto : DatosEjecucionDto
{
    [Range(1, int.MaxValue)] public int TareaId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<InsumoUtilizadoDto>? InsumosUtilizados { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? MaquinariaUtilizadaIds { get; set; }

    public override IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        foreach (var error in base.Validate(context)) yield return error;
        var insumos = InsumosUtilizados ?? [];
        if (insumos.Any(i => i is null) || insumos.Select(i => i?.InsumoId).Distinct().Count() != insumos.Count)
            yield return new("No se admiten insumos vacíos o repetidos en esta carga.", [nameof(InsumosUtilizados)]);
        for (var n = 0; n < insumos.Count; n++)
        {
            if (insumos[n] is not { } insumo) continue;
            var errores = new List<ValidationResult>();
            Validator.TryValidateObject(insumo, new(insumo), errores, true);
            foreach (var error in errores)
                yield return new($"Insumo {n + 1}: {error.ErrorMessage}", [nameof(InsumosUtilizados)]);
        }
        if (MaquinariaUtilizadaIds is { } maquinas && (maquinas.Any(id => id <= 0) || maquinas.Distinct().Count() != maquinas.Count))
            yield return new("Seleccioná maquinaria sin identificadores repetidos.", [nameof(MaquinariaUtilizadaIds)]);
    }
}
