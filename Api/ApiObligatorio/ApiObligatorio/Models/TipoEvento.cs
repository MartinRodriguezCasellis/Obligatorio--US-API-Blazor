namespace ApiObligatorio.Models
{
    public class TipoEvento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}

