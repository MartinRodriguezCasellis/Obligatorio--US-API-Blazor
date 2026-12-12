namespace ApiObligatorio.Models
{
    public class TareaMaquinaria
    {
        public int TareaId { get; set; }
        public int MaquinariaId { get; set; }
        public bool Activo { get; set; } = true;

        public Tarea Tarea { get; set; } = null!;

        public Maquinaria Maquinaria { get; set; } = null!;
    }
}

