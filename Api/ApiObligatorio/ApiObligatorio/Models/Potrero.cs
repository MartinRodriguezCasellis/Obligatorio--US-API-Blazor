namespace ApiObligatorio.Models
{
    public class Potrero
    {
        public int Id { get; set; }
        public int EstablecimientoId { get; set; }
        public string Nombre { get; set; } = null!;
        public string LimitesGeoJson { get; set; } = null!;
        public decimal SuperficieHa { get; set; }
        public bool Activo { get; set; } = true;

        public Establecimiento Establecimiento { get; set; } = null!;

        public ICollection<Campania> Campanias { get; set; } = new List<Campania>();
    }
}

