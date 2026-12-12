namespace ApiObligatorio.Models
{
    public class Auditoria
    {
        public long Id { get; set; }
        public int UsuarioId { get; set; }
        public int? EmpresaId { get; set; }
        public DateTime FechaHoraCambio { get; set; }
        public string Entidad { get; set; } = null!;
        public string ClaveRegistro { get; set; } = null!;
        public string Accion { get; set; } = null!;
        public string Cambios { get; set; } = null!;

        public Usuario Usuario { get; set; } = null!;

        public Empresa? Empresa { get; set; }
    }
}

