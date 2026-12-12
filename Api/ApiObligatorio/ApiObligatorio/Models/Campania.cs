namespace ApiObligatorio.Models
{
    public class Campania
    {
        public int Id { get; set; }
        public int PotreroId { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public bool Activo { get; set; } = true;

        public Potrero Potrero { get; set; } = null!;

        public ICollection<CampaniaCultivo> Cultivos { get; set; } = new List<CampaniaCultivo>();

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}

