using System.ComponentModel.DataAnnotations;
using System.Text;
namespace ApiObligatorio.DTOs.Validaciones;
[AttributeUsage(AttributeTargets.Property)]
public sealed class TextUtf8Attribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is null || value is string texto && Encoding.UTF8.GetByteCount(texto) <= 65535;
    public override string FormatErrorMessage(string name) => $"{name} no puede superar los 65535 bytes de la columna TEXT en UTF-8.";
}
