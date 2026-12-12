namespace ApiObligatorio.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public int CampaniaId { get; set; }
        public int TipoEventoId { get; set; }
        public int RegistradoPorId { get; set; }
        public DateTime FechaHoraOcurrencia { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string Descripcion { get; set; } = null!;
        public bool Activo { get; set; } = true;
        public int Version { get; set; } = 1;
        public Guid? ClaveCliente { get; set; }

        public Campania Campania { get; set; } = null!;

        public TipoEvento TipoEvento { get; set; } = null!;

        public Usuario RegistradoPor { get; set; } = null!;

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();

        public ICollection<Fotografia> Fotografias { get; set; } = new List<Fotografia>();
    }
}

