namespace ApiObligatorio.Models
{
    public class EvaluacionTarea
    {
        public int Id { get; set; }
        public int TareaId { get; set; }
        public int EvaluadaPorId { get; set; }
        public DateTime FechaHoraEvaluacion { get; set; }
        public string Resultado { get; set; } = null!;
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;

        public Tarea Tarea { get; set; } = null!;

        public Usuario EvaluadaPor { get; set; } = null!;
    }
}

