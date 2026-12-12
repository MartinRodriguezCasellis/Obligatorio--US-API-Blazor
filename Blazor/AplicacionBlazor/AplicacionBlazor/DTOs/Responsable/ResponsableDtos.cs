using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Responsable;

public sealed record ResponsableDto(int UsuarioId, string NombreCompleto, bool Activo, bool AccesoVigente);
public sealed record ResponsableDisponibleDto(int UsuarioId, string NombreCompleto);
public sealed record AsignacionResponsableDto(int UsuarioId, string NombreCompleto, bool Activo, bool AccesoVigente, string Resultado);
public sealed class AsignarResponsableDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un usuario válido.")]
    public int UsuarioId { get; set; }
}
