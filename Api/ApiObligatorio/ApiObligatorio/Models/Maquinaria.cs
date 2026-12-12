namespace ApiObligatorio.Models
{
    public class Maquinaria
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Identificacion { get; set; }
        public bool Activo { get; set; } = true;

        public Empresa Empresa { get; set; } = null!;

        public ICollection<TareaMaquinaria> TareasMaquinarias { get; set; } = new List<TareaMaquinaria>();
    }
}

