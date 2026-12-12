using System.ComponentModel.DataAnnotations;

namespace ApiObligatorio.DTOs.Validaciones;

[AttributeUsage(AttributeTargets.Property)]
public sealed class DecimalesMaximosAttribute(int decimales) : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is null || value is decimal numero && decimal.Round(numero, decimales) == numero;

    public override string FormatErrorMessage(string name) =>
        $"{name} admite como máximo {decimales} decimales.";
}
