using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using ApiObligatorio.Models;
using Microsoft.AspNetCore.Identity;

namespace ApiObligatorio.Security;

public static class Credenciales
{
    public static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
    public static bool EmailValido(string? email) => !string.IsNullOrWhiteSpace(email) &&
        email.Length <= 254 && new EmailAddressAttribute().IsValid(NormalizarEmail(email));
    public static void ValidarAlta(string? nombre, string? password)
    {
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 150)
            throw Invalido("NombreCompleto es obligatorio y admite hasta 150 caracteres.", "NombreCompleto");
        if (password is null || password.Length is < 8 or > 128)
            throw Invalido("La contraseña nueva debe tener entre 8 y 128 caracteres.", "Password");
    }
    public static ValidationException Invalido(string mensaje, string campo) =>
        new(new ValidationResult(mensaje, [campo]), null, null);
}

public sealed class HashAusente
{
    public string Valor { get; } = new PasswordHasher<Usuario>().HashPassword(new Usuario(),
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class EmailSigaAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is string email && Credenciales.EmailValido(email);
}

