using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiObligatorio.Data
{
    public class SigaDbContext : DbContext
    {
        public SigaDbContext(DbContextOptions<SigaDbContext> options) : base(options)
        {
        }

        public DbSet<Empresa> Empresas => Set<Empresa>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
        public DbSet<Establecimiento> Establecimientos => Set<Establecimiento>();
        public DbSet<EstablecimientoResponsable> EstablecimientosResponsables => Set<EstablecimientoResponsable>();
        public DbSet<Potrero> Potreros => Set<Potrero>();
        public DbSet<Cultivo> Cultivos => Set<Cultivo>();
        public DbSet<Campania> Campanias => Set<Campania>();
        public DbSet<CampaniaCultivo> CampaniasCultivos => Set<CampaniaCultivo>();
        public DbSet<TipoEvento> TiposEvento => Set<TipoEvento>();
        public DbSet<Evento> Eventos => Set<Evento>();
        public DbSet<TipoTarea> TiposTarea => Set<TipoTarea>();
        public DbSet<Contratista> Contratistas => Set<Contratista>();
        public DbSet<Tarea> Tareas => Set<Tarea>();
        public DbSet<EjecucionTarea> EjecucionesTarea => Set<EjecucionTarea>();
        public DbSet<Cosecha> Cosechas => Set<Cosecha>();
        public DbSet<EvaluacionTarea> EvaluacionesTarea => Set<EvaluacionTarea>();
        public DbSet<Insumo> Insumos => Set<Insumo>();
        public DbSet<TareaInsumo> TareasInsumos => Set<TareaInsumo>();
        public DbSet<Maquinaria> Maquinarias => Set<Maquinaria>();
        public DbSet<TareaMaquinaria> TareasMaquinarias => Set<TareaMaquinaria>();
        public DbSet<Fotografia> Fotografias => Set<Fotografia>();
        public DbSet<Auditoria> Auditorias => Set<Auditoria>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigaDbContext).Assembly);
        }
    }
}

