namespace ApiObligatorio.Models
{
    public class EstablecimientoResponsable
    {
        public int EstablecimientoId { get; set; }
        public int UsuarioId { get; set; }
        public bool Activo { get; set; } = true;

        public Establecimiento Establecimiento { get; set; } = null!;

        public Usuario Usuario { get; set; } = null!;
    }
}

