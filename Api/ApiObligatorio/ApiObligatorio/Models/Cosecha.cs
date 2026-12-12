namespace ApiObligatorio.Models
{
    public class Cosecha
    {
        public int TareaId { get; set; }
        public int CampaniaCultivoId { get; set; }
        public decimal ProduccionKg { get; set; }
        public decimal SuperficieCosechadaHa { get; set; }
        public string Destino { get; set; } = null!;

        public Tarea Tarea { get; set; } = null!;

        public CampaniaCultivo CampaniaCultivo { get; set; } = null!;
    }
}

