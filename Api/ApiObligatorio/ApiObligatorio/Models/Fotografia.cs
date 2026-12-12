namespace ApiObligatorio.Models
{
    public class Fotografia
    {
        public int Id { get; set; }
        public int? EventoId { get; set; }
        public int? EjecucionTareaId { get; set; }
        public int TomadaPorId { get; set; }
        public DateTime FechaHoraToma { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public string ClaveArchivo { get; set; } = null!;
        public bool Activo { get; set; } = true;
        public Guid? ClaveCliente { get; set; }

        public Evento? Evento { get; set; }

        public EjecucionTarea? EjecucionTarea { get; set; }

        public Usuario TomadaPor { get; set; } = null!;
    }
}

