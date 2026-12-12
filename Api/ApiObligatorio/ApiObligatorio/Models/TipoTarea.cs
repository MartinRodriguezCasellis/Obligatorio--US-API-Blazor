namespace ApiObligatorio.Models
{
    public class TipoTarea
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}

