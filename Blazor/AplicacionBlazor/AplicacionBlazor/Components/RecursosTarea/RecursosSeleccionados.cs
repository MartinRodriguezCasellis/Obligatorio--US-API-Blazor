using AplicacionBlazor.DTOs.RecursosTarea;

namespace AplicacionBlazor.Components.RecursosTarea;

public sealed record RecursosSeleccionados(IReadOnlyList<InsumoUtilizadoDto> Insumos, IReadOnlyList<int> Maquinarias);
