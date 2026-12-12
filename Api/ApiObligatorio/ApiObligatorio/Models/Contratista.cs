namespace ApiObligatorio.Models
{
    public class Contratista
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string NombreORazonSocial { get; set; } = null!;
        public string? DocumentoORut { get; set; }
        public string? Telefono { get; set; }
        public bool Activo { get; set; } = true;

        public Empresa Empresa { get; set; } = null!;

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}

