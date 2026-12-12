using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.DTOs.Empresa;

public sealed record EmpresaDto(int Id, string Nombre, bool Activo);

public class DatosEmpresaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = "";
}
public sealed class CrearEmpresaDto : DatosEmpresaDto;
public sealed class ActualizarEmpresaDto : DatosEmpresaDto;
