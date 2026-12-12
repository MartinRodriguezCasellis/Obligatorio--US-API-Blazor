using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace AplicacionBlazor.DTOs.Cosecha;
public sealed class PrepararCosechaDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Elegí un cultivo elegible de esta campaña.")]
    public int CampaniaCultivoId { get; set; }
    [JsonRequired, Range(typeof(decimal), "0", "99999999999.999", ParseLimitsInInvariantCulture = true, ErrorMessage = "La producción debe estar entre 0 y 99999999999,999 kg.")]
    public decimal ProduccionKg { get; set; }
    [Range(typeof(decimal), "0.0001", "99999999.9999", ParseLimitsInInvariantCulture = true, ErrorMessage = "La superficie debe estar entre 0,0001 y 99999999,9999 ha.")]
    public decimal SuperficieCosechadaHa { get; set; }
    [Required(ErrorMessage = "Elegí un destino."), StringLength(15), RegularExpression("^(Grano|Silo|Fardo|Otro)$", ErrorMessage = "Elegí Grano, Silo, Fardo u Otro.")]
    public string Destino { get; set; } = "";
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (decimal.Round(ProduccionKg, 3) != ProduccionKg) yield return new("La producción admite hasta 3 decimales.", [nameof(ProduccionKg)]);
        if (decimal.Round(SuperficieCosechadaHa, 4) != SuperficieCosechadaHa) yield return new("La superficie admite hasta 4 decimales.", [nameof(SuperficieCosechadaHa)]);
    }
}
