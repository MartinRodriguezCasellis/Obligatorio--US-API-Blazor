namespace ApiObligatorio.Models
{
    public class Establecimiento
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Ubicacion { get; set; } = null!;
        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }
        public decimal SuperficieHa { get; set; }
        public bool Activo { get; set; } = true;

        public Empresa Empresa { get; set; } = null!;

        public ICollection<EstablecimientoResponsable> Responsables { get; set; } = new List<EstablecimientoResponsable>();

        public ICollection<Potrero> Potreros { get; set; } = new List<Potrero>();
    }
}

