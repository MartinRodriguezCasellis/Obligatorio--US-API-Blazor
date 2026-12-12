using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.TipoEvento;

public sealed record ActualizarTipoEventoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public string Nombre { get; init; } = string.Empty;
}
