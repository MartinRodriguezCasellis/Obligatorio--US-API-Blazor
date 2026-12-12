namespace ApiObligatorio.Models
{
    public class Cultivo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<CampaniaCultivo> CampaniasCultivos { get; set; } = new List<CampaniaCultivo>();
    }
}

