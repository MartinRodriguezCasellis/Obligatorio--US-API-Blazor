namespace ApiObligatorio.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> UsuariosRoles { get; set; } = new List<UsuarioRol>();

        public ICollection<Establecimiento> Establecimientos { get; set; } = new List<Establecimiento>();

        public ICollection<Contratista> Contratistas { get; set; } = new List<Contratista>();

        public ICollection<Insumo> Insumos { get; set; } = new List<Insumo>();

        public ICollection<Maquinaria> Maquinarias { get; set; } = new List<Maquinaria>();

        public ICollection<Auditoria> Auditorias { get; set; } = new List<Auditoria>();
    }
}

