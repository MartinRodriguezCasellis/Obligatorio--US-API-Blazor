namespace ApiObligatorio.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public int CampaniaId { get; set; }
        public int? EventoOrigenId { get; set; }
        public int TipoTareaId { get; set; }
        public int? ContratistaId { get; set; }
        public int CreadaPorId { get; set; }
        public DateTime FechaHoraCreacion { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }
        public decimal? SuperficieObjetivoHa { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public int? CerradaPorId { get; set; }
        public DateTime? FechaHoraCierre { get; set; }
        public decimal? CostoTotal { get; set; }
        public bool Activo { get; set; } = true;
        public int Version { get; set; } = 1;

        public Campania Campania { get; set; } = null!;

        public Evento? EventoOrigen { get; set; }

        public TipoTarea TipoTarea { get; set; } = null!;

        public Contratista? Contratista { get; set; }

        public Usuario CreadaPor { get; set; } = null!;

        public Usuario? CerradaPor { get; set; }

        public ICollection<EjecucionTarea> Ejecuciones { get; set; } = new List<EjecucionTarea>();

        public Cosecha? Cosecha { get; set; }

        public ICollection<EvaluacionTarea> Evaluaciones { get; set; } = new List<EvaluacionTarea>();

        public ICollection<TareaInsumo> Insumos { get; set; } = new List<TareaInsumo>();

        public ICollection<TareaMaquinaria> Maquinarias { get; set; } = new List<TareaMaquinaria>();
    }
}

