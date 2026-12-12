namespace ApiObligatorio.Models
{
    public class TareaInsumo
    {
        public int TareaId { get; set; }
        public int InsumoId { get; set; }
        public decimal Cantidad { get; set; }
        public bool Activo { get; set; } = true;

        public Tarea Tarea { get; set; } = null!;

        public Insumo Insumo { get; set; } = null!;
    }
}

