namespace ApiObligatorio.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Ambito { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> UsuariosRoles { get; set; } = new List<UsuarioRol>();
    }
}

