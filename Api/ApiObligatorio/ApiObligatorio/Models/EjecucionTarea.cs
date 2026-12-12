namespace ApiObligatorio.Models
{
    public class EjecucionTarea
    {
        public int Id { get; set; }
        public int TareaId { get; set; }
        public DateTime FechaHoraRealizacion { get; set; }
        public int? RealizadaPorId { get; set; }
        public int RegistradaPorId { get; set; }
        public decimal? SuperficieTrabajadaHa { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;
        public int Version { get; set; } = 1;
        public Guid? ClaveCliente { get; set; }

        public Tarea Tarea { get; set; } = null!;

        public Usuario? RealizadaPor { get; set; }

        public Usuario RegistradaPor { get; set; } = null!;

        public ICollection<Fotografia> Fotografias { get; set; } = new List<Fotografia>();
    }
}

