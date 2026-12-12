namespace ApiObligatorio.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> Roles { get; set; } = new List<UsuarioRol>();

        public ICollection<EstablecimientoResponsable> EstablecimientosResponsables { get; set; } = new List<EstablecimientoResponsable>();

        public ICollection<Evento> EventosRegistrados { get; set; } = new List<Evento>();

        public ICollection<Tarea> TareasCreadas { get; set; } = new List<Tarea>();

        public ICollection<Tarea> TareasCerradas { get; set; } = new List<Tarea>();

        public ICollection<EjecucionTarea> EjecucionesRealizadas { get; set; } = new List<EjecucionTarea>();

        public ICollection<EjecucionTarea> EjecucionesRegistradas { get; set; } = new List<EjecucionTarea>();

        public ICollection<EvaluacionTarea> EvaluacionesRealizadas { get; set; } = new List<EvaluacionTarea>();

        public ICollection<Fotografia> FotografiasTomadas { get; set; } = new List<Fotografia>();

        public ICollection<Auditoria> Auditorias { get; set; } = new List<Auditoria>();
    }
}

