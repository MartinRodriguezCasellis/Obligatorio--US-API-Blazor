using System.ComponentModel.DataAnnotations;

namespace AplicacionBlazor.Components.Acceso;

public sealed class DatosContrasena : IValidatableObject
{
    public bool Restablecimiento { get; set; }
    public string PasswordActual { get; set; } = "";
    [Required(AllowEmptyStrings = true), MinLength(8, ErrorMessage = "La contraseña nueva debe tener entre 8 y 128 caracteres."), MaxLength(128, ErrorMessage = "La contraseña nueva debe tener entre 8 y 128 caracteres.")]
    public string PasswordNueva { get; set; } = "";
    [Compare(nameof(PasswordNueva), ErrorMessage = "La confirmación debe coincidir exactamente con la contraseña nueva.")]
    public string Confirmacion { get; set; } = "";
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Restablecimiento && string.IsNullOrEmpty(PasswordActual))
            yield return new("Ingresá la contraseña actual.", [nameof(PasswordActual)]);
    }
    public void Limpiar() { PasswordActual = ""; PasswordNueva = ""; Confirmacion = ""; }
}
