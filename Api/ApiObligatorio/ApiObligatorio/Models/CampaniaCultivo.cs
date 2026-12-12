namespace ApiObligatorio.Models
{
    public class CampaniaCultivo
    {
        public int Id { get; set; }
        public int CampaniaId { get; set; }
        public int CultivoId { get; set; }
        public string Estado { get; set; } = "EnCurso";
        public DateOnly? FechaFin { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;

        public Campania Campania { get; set; } = null!;

        public Cultivo Cultivo { get; set; } = null!;

        public ICollection<Cosecha> Cosechas { get; set; } = new List<Cosecha>();
    }
}

