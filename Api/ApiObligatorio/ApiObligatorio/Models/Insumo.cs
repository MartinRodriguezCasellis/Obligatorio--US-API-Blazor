namespace ApiObligatorio.Models
{
    public class Insumo
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Nombre { get; set; } = null!;
        public string UnidadMedida { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public Empresa Empresa { get; set; } = null!;

        public ICollection<TareaInsumo> TareasInsumos { get; set; } = new List<TareaInsumo>();
    }
}

