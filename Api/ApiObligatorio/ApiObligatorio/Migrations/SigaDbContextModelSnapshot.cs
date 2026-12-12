using System;
using ApiObligatorio.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace ApiObligatorio.Migrations
{
    [DbContext(typeof(SigaDbContext))]
    partial class SigaDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.9")
                .HasAnnotation("Relational:MaxIdentifierLength", 64);

            modelBuilder.Entity("ApiObligatorio.Models.Auditoria", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    b.Property<string>("Accion")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("Cambios")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("ClaveRegistro")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<int?>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<string>("Entidad")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("varchar(80)");

                    b.Property<DateTime>("FechaHoraCambio")
                        .HasColumnType("datetime");

                    b.Property<int>("UsuarioId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("EmpresaId", "FechaHoraCambio")
                        .HasDatabaseName("ix_auditoria_empresa_fecha");

                    b.HasIndex("UsuarioId", "FechaHoraCambio")
                        .HasDatabaseName("ix_auditoria_usuario_fecha");

                    b.ToTable("Auditoria", null, t =>
                        {
                            t.HasCheckConstraint("chk_auditoria_accion", "Accion IN ('Alta', 'Modificacion', 'Inactivacion', 'Reactivacion')");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Campania", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<DateTime?>("FechaFin")
                        .HasColumnType("date");

                    b.Property<DateTime>("FechaInicio")
                        .HasColumnType("date");

                    b.Property<int>("PotreroId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("PotreroId", "FechaInicio")
                        .HasDatabaseName("ix_campania_potrero_inicio");

                    b.ToTable("Campania", null, t =>
                        {
                            t.HasCheckConstraint("chk_campania_fechas", "FechaFin IS NULL OR FechaFin >= FechaInicio");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.CampaniaCultivo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("CampaniaId")
                        .HasColumnType("int");

                    b.Property<int>("CultivoId")
                        .HasColumnType("int");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(15)
                        .HasColumnType("varchar(15)")
                        .HasDefaultValue("EnCurso");

                    b.Property<DateTime?>("FechaFin")
                        .HasColumnType("date");

                    b.Property<string>("Observaciones")
                        .HasColumnType("text");

                    b.HasKey("Id");

                    b.HasIndex("CultivoId");

                    b.HasIndex("CampaniaId", "CultivoId")
                        .IsUnique()
                        .HasDatabaseName("uq_campaniacultivo");

                    b.ToTable("CampaniaCultivo", null, t =>
                        {
                            t.HasCheckConstraint("chk_campaniacultivo_estado", "Estado IN ('EnCurso', 'Cosechado', 'Perdido')");

                            t.HasCheckConstraint("chk_campaniacultivo_fin", "(Estado = 'EnCurso' AND FechaFin IS NULL) OR (Estado IN ('Cosechado', 'Perdido') AND FechaFin IS NOT NULL)");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Contratista", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("DocumentoORut")
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)");

                    b.Property<int>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<string>("NombreORazonSocial")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.Property<string>("Telefono")
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)");

                    b.HasKey("Id");

                    b.HasIndex("EmpresaId", "DocumentoORut")
                        .IsUnique()
                        .HasDatabaseName("uq_contratista_empresa_documento");

                    b.ToTable("Contratista", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Cosecha", b =>
                {
                    b.Property<int>("TareaId")
                        .HasColumnType("int");

                    b.Property<int>("CampaniaCultivoId")
                        .HasColumnType("int");

                    b.Property<string>("Destino")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("varchar(15)");

                    b.Property<decimal>("ProduccionKg")
                        .HasPrecision(14, 3)
                        .HasColumnType("decimal(14,3)");

                    b.Property<decimal>("SuperficieCosechadaHa")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.HasKey("TareaId");

                    b.HasIndex("CampaniaCultivoId")
                        .HasDatabaseName("ix_cosecha_campaniacultivo");

                    b.ToTable("Cosecha", null, t =>
                        {
                            t.HasCheckConstraint("chk_cosecha_destino", "Destino IN ('Grano', 'Silo', 'Fardo', 'Otro')");

                            t.HasCheckConstraint("chk_cosecha_produccion", "ProduccionKg >= 0");

                            t.HasCheckConstraint("chk_cosecha_superficie", "SuperficieCosechadaHa > 0");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Cultivo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)");

                    b.HasKey("Id");

                    b.HasIndex("Nombre")
                        .IsUnique();

                    b.ToTable("Cultivo", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.EjecucionTarea", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<Guid?>("ClaveCliente")
                        .HasColumnType("char(36)");

                    b.Property<DateTime>("FechaHoraRealizacion")
                        .HasColumnType("datetime");

                    b.Property<string>("Observaciones")
                        .HasColumnType("text");

                    b.Property<int?>("RealizadaPorId")
                        .HasColumnType("int");

                    b.Property<int>("RegistradaPorId")
                        .HasColumnType("int");

                    b.Property<decimal?>("SuperficieTrabajadaHa")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.Property<int>("TareaId")
                        .HasColumnType("int");

                    b.Property<int>("Version")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.HasKey("Id");

                    b.HasIndex("RealizadaPorId");

                    b.HasIndex("RegistradaPorId");

                    b.HasIndex("ClaveCliente", "RegistradaPorId")
                        .IsUnique()
                        .HasDatabaseName("uq_ejecucion_clave_cliente");

                    b.HasIndex("TareaId", "FechaHoraRealizacion")
                        .HasDatabaseName("ix_ejecucion_tarea_fecha");

                    b.ToTable("EjecucionTarea", null, t =>
                        {
                            t.HasCheckConstraint("chk_ejecucion_superficie", "SuperficieTrabajadaHa IS NULL OR SuperficieTrabajadaHa > 0");

                            t.HasCheckConstraint("chk_ejecucion_version", "Version >= 1");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Empresa", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.HasKey("Id");

                    b.ToTable("Empresa", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Establecimiento", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<decimal?>("Latitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<decimal?>("Longitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.Property<decimal>("SuperficieHa")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.Property<string>("Ubicacion")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)");

                    b.HasKey("Id");

                    b.HasIndex("EmpresaId", "Nombre")
                        .HasDatabaseName("ix_establecimiento_empresa_nombre");

                    b.ToTable("Establecimiento", null, t =>
                        {
                            t.HasCheckConstraint("chk_establecimiento_latitud", "Latitud BETWEEN -90 AND 90");

                            t.HasCheckConstraint("chk_establecimiento_longitud", "Longitud BETWEEN -180 AND 180");

                            t.HasCheckConstraint("chk_establecimiento_punto", "(Latitud IS NULL AND Longitud IS NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");

                            t.HasCheckConstraint("chk_establecimiento_superficie", "SuperficieHa > 0");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.EstablecimientoResponsable", b =>
                {
                    b.Property<int>("EstablecimientoId")
                        .HasColumnType("int");

                    b.Property<int>("UsuarioId")
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.HasKey("EstablecimientoId", "UsuarioId");

                    b.HasIndex("UsuarioId")
                        .HasDatabaseName("ix_responsable_usuario");

                    b.ToTable("EstablecimientoResponsable", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.EvaluacionTarea", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("EvaluadaPorId")
                        .HasColumnType("int");

                    b.Property<DateTime>("FechaHoraEvaluacion")
                        .HasColumnType("datetime");

                    b.Property<string>("Observaciones")
                        .HasColumnType("text");

                    b.Property<string>("Resultado")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)");

                    b.Property<int>("TareaId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("EvaluadaPorId");

                    b.HasIndex("TareaId", "FechaHoraEvaluacion")
                        .HasDatabaseName("ix_evaluacion_tarea_fecha");

                    b.ToTable("EvaluacionTarea", null, t =>
                        {
                            t.HasCheckConstraint("chk_evaluacion_resultado", "Resultado IN ('Resuelto', 'Parcial', 'NoResuelto', 'NoConcluyente')");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Evento", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("CampaniaId")
                        .HasColumnType("int");

                    b.Property<Guid?>("ClaveCliente")
                        .HasColumnType("char(36)");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<DateTime>("FechaHoraOcurrencia")
                        .HasColumnType("datetime");

                    b.Property<decimal>("Latitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<decimal>("Longitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<int>("RegistradoPorId")
                        .HasColumnType("int");

                    b.Property<int>("TipoEventoId")
                        .HasColumnType("int");

                    b.Property<int>("Version")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.HasKey("Id");

                    b.HasIndex("RegistradoPorId");

                    b.HasIndex("CampaniaId", "FechaHoraOcurrencia")
                        .HasDatabaseName("ix_evento_campania_fecha");

                    b.HasIndex("ClaveCliente", "RegistradoPorId")
                        .IsUnique()
                        .HasDatabaseName("uq_evento_clave_cliente");

                    b.HasIndex("TipoEventoId", "FechaHoraOcurrencia")
                        .HasDatabaseName("ix_evento_tipo_fecha");

                    b.ToTable("Evento", null, t =>
                        {
                            t.HasCheckConstraint("chk_evento_latitud", "Latitud BETWEEN -90 AND 90");

                            t.HasCheckConstraint("chk_evento_longitud", "Longitud BETWEEN -180 AND 180");

                            t.HasCheckConstraint("chk_evento_version", "Version >= 1");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Fotografia", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("ClaveArchivo")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)");

                    b.Property<Guid?>("ClaveCliente")
                        .HasColumnType("char(36)");

                    b.Property<int?>("EjecucionTareaId")
                        .HasColumnType("int");

                    b.Property<int?>("EventoId")
                        .HasColumnType("int");

                    b.Property<DateTime>("FechaHoraToma")
                        .HasColumnType("datetime");

                    b.Property<decimal>("Latitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<decimal>("Longitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<int>("TomadaPorId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ClaveArchivo")
                        .IsUnique();

                    b.HasIndex("EjecucionTareaId")
                        .HasDatabaseName("ix_fotografia_ejecucion");

                    b.HasIndex("EventoId")
                        .HasDatabaseName("ix_fotografia_evento");

                    b.HasIndex("TomadaPorId");

                    b.HasIndex("ClaveCliente", "TomadaPorId")
                        .IsUnique()
                        .HasDatabaseName("uq_fotografia_clave_cliente");

                    b.ToTable("Fotografia", null, t =>
                        {
                            t.HasCheckConstraint("chk_fotografia_contexto_exclusivo", "(EventoId IS NOT NULL AND EjecucionTareaId IS NULL) OR (EventoId IS NULL AND EjecucionTareaId IS NOT NULL)");

                            t.HasCheckConstraint("chk_fotografia_latitud", "Latitud BETWEEN -90 AND 90");

                            t.HasCheckConstraint("chk_fotografia_longitud", "Longitud BETWEEN -180 AND 180");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Insumo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.Property<string>("UnidadMedida")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("EmpresaId", "Nombre", "UnidadMedida")
                        .IsUnique()
                        .HasDatabaseName("uq_insumo_empresa_nombre_unidad");

                    b.ToTable("Insumo", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Maquinaria", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<string>("Identificacion")
                        .HasMaxLength(80)
                        .HasColumnType("varchar(80)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("EmpresaId", "Identificacion")
                        .IsUnique()
                        .HasDatabaseName("uq_maquinaria_empresa_identificacion");

                    b.ToTable("Maquinaria", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Potrero", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("EstablecimientoId")
                        .HasColumnType("int");

                    b.Property<string>("LimitesGeoJson")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)");

                    b.Property<decimal>("SuperficieHa")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.HasKey("Id");

                    b.HasIndex("EstablecimientoId", "Nombre")
                        .HasDatabaseName("ix_potrero_establecimiento_nombre");

                    b.ToTable("Potrero", null, t =>
                        {
                            t.HasCheckConstraint("chk_potrero_superficie", "SuperficieHa > 0");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Rol", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Ambito")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("varchar(15)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("varchar(60)");

                    b.HasKey("Id");

                    b.HasIndex("Nombre")
                        .IsUnique();

                    b.ToTable("Rol", null, t =>
                        {
                            t.HasCheckConstraint("chk_rol_ambito", "Ambito IN ('Plataforma', 'Empresa')");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.Tarea", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int>("CampaniaId")
                        .HasColumnType("int");

                    b.Property<int?>("CerradaPorId")
                        .HasColumnType("int");

                    b.Property<int?>("ContratistaId")
                        .HasColumnType("int");

                    b.Property<decimal?>("CostoTotal")
                        .HasPrecision(14, 2)
                        .HasColumnType("decimal(14,2)");

                    b.Property<int>("CreadaPorId")
                        .HasColumnType("int");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasColumnType("text");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(15)
                        .HasColumnType("varchar(15)")
                        .HasDefaultValue("Pendiente");

                    b.Property<int?>("EventoOrigenId")
                        .HasColumnType("int");

                    b.Property<DateTime?>("FechaHoraCierre")
                        .HasColumnType("datetime");

                    b.Property<DateTime>("FechaHoraCreacion")
                        .HasColumnType("datetime");

                    b.Property<decimal?>("Latitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<decimal?>("Longitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("decimal(9,6)");

                    b.Property<decimal?>("SuperficieObjetivoHa")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.Property<int>("TipoTareaId")
                        .HasColumnType("int");

                    b.Property<int>("Version")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.HasKey("Id");

                    b.HasIndex("CerradaPorId");

                    b.HasIndex("ContratistaId")
                        .HasDatabaseName("ix_tarea_contratista");

                    b.HasIndex("CreadaPorId");

                    b.HasIndex("EventoOrigenId")
                        .HasDatabaseName("ix_tarea_evento");

                    b.HasIndex("TipoTareaId");

                    b.HasIndex("CampaniaId", "Estado")
                        .HasDatabaseName("ix_tarea_campania_estado");

                    b.ToTable("Tarea", null, t =>
                        {
                            t.HasCheckConstraint("chk_tarea_cierre", "((Estado IN ('Pendiente', 'EnCurso')) AND CerradaPorId IS NULL AND FechaHoraCierre IS NULL) OR ((Estado IN ('Realizada', 'Cancelada')) AND CerradaPorId IS NOT NULL AND FechaHoraCierre IS NOT NULL AND CostoTotal IS NOT NULL)");

                            t.HasCheckConstraint("chk_tarea_costo", "CostoTotal IS NULL OR CostoTotal >= 0");

                            t.HasCheckConstraint("chk_tarea_estado", "Estado IN ('Pendiente', 'EnCurso', 'Realizada', 'Cancelada')");

                            t.HasCheckConstraint("chk_tarea_fechas", "FechaHoraCierre IS NULL OR FechaHoraCierre >= FechaHoraCreacion");

                            t.HasCheckConstraint("chk_tarea_latitud", "Latitud BETWEEN -90 AND 90");

                            t.HasCheckConstraint("chk_tarea_longitud", "Longitud BETWEEN -180 AND 180");

                            t.HasCheckConstraint("chk_tarea_superficie", "SuperficieObjetivoHa IS NULL OR SuperficieObjetivoHa > 0");

                            t.HasCheckConstraint("chk_tarea_ubicacion", "(Latitud IS NULL AND Longitud IS NULL AND EventoOrigenId IS NOT NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");

                            t.HasCheckConstraint("chk_tarea_version", "Version >= 1");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.TareaInsumo", b =>
                {
                    b.Property<int>("TareaId")
                        .HasColumnType("int");

                    b.Property<int>("InsumoId")
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<decimal>("Cantidad")
                        .HasPrecision(14, 3)
                        .HasColumnType("decimal(14,3)");

                    b.HasKey("TareaId", "InsumoId");

                    b.HasIndex("InsumoId")
                        .HasDatabaseName("ix_tareainsumo_insumo");

                    b.ToTable("TareaInsumo", null, t =>
                        {
                            t.HasCheckConstraint("chk_tareainsumo_cantidad", "Cantidad > 0");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.TareaMaquinaria", b =>
                {
                    b.Property<int>("TareaId")
                        .HasColumnType("int");

                    b.Property<int>("MaquinariaId")
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.HasKey("TareaId", "MaquinariaId");

                    b.HasIndex("MaquinariaId")
                        .HasDatabaseName("ix_tareamaquinaria_maquinaria");

                    b.ToTable("TareaMaquinaria", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.TipoEvento", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Categoria")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("varchar(120)");

                    b.HasKey("Id");

                    b.HasIndex("Categoria", "Nombre")
                        .IsUnique()
                        .HasDatabaseName("uq_tipoevento_categoria_nombre");

                    b.ToTable("TipoEvento", null, t =>
                        {
                            t.HasCheckConstraint("chk_tipoevento_categoria", "Categoria IN ('Maleza', 'Plaga', 'Enfermedad', 'Climatico', 'Otro')");
                        });
                });

            modelBuilder.Entity("ApiObligatorio.Models.TipoTarea", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(40)
                        .HasColumnType("varchar(40)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)");

                    b.HasKey("Id");

                    b.HasIndex("Codigo")
                        .IsUnique();

                    b.HasIndex("Nombre")
                        .IsUnique();

                    b.ToTable("TipoTarea", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Usuario", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(254)
                        .HasColumnType("varchar(254)");

                    b.Property<string>("NombreCompleto")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.ToTable("Usuario", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.UsuarioRol", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("tinyint(1)")
                        .HasDefaultValue(true);

                    b.Property<int?>("EmpresaId")
                        .HasColumnType("int");

                    b.Property<int>("RolId")
                        .HasColumnType("int");

                    b.Property<int>("UsuarioId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("RolId");

                    b.HasIndex("UsuarioId");

                    b.HasIndex("EmpresaId", "UsuarioId")
                        .HasDatabaseName("ix_usuariorol_empresa_usuario");

                    b.ToTable("UsuarioRol", (string)null);
                });

            modelBuilder.Entity("ApiObligatorio.Models.Auditoria", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("Auditorias")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_auditoria_empresa");

                    b.HasOne("ApiObligatorio.Models.Usuario", "Usuario")
                        .WithMany("Auditorias")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_auditoria_usuario");

                    b.Navigation("Empresa");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Campania", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Potrero", "Potrero")
                        .WithMany("Campanias")
                        .HasForeignKey("PotreroId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_campania_potrero");

                    b.Navigation("Potrero");
                });

            modelBuilder.Entity("ApiObligatorio.Models.CampaniaCultivo", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Campania", "Campania")
                        .WithMany("Cultivos")
                        .HasForeignKey("CampaniaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_campaniacultivo_campania");

                    b.HasOne("ApiObligatorio.Models.Cultivo", "Cultivo")
                        .WithMany("CampaniasCultivos")
                        .HasForeignKey("CultivoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_campaniacultivo_cultivo");

                    b.Navigation("Campania");

                    b.Navigation("Cultivo");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Contratista", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("Contratistas")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_contratista_empresa");

                    b.Navigation("Empresa");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Cosecha", b =>
                {
                    b.HasOne("ApiObligatorio.Models.CampaniaCultivo", "CampaniaCultivo")
                        .WithMany("Cosechas")
                        .HasForeignKey("CampaniaCultivoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_cosecha_campaniacultivo");

                    b.HasOne("ApiObligatorio.Models.Tarea", "Tarea")
                        .WithOne("Cosecha")
                        .HasForeignKey("ApiObligatorio.Models.Cosecha", "TareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_cosecha_tarea");

                    b.Navigation("CampaniaCultivo");

                    b.Navigation("Tarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.EjecucionTarea", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Usuario", "RealizadaPor")
                        .WithMany("EjecucionesRealizadas")
                        .HasForeignKey("RealizadaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_ejecucion_ejecutor");

                    b.HasOne("ApiObligatorio.Models.Usuario", "RegistradaPor")
                        .WithMany("EjecucionesRegistradas")
                        .HasForeignKey("RegistradaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_ejecucion_registrador");

                    b.HasOne("ApiObligatorio.Models.Tarea", "Tarea")
                        .WithMany("Ejecuciones")
                        .HasForeignKey("TareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_ejecucion_tarea");

                    b.Navigation("RealizadaPor");

                    b.Navigation("RegistradaPor");

                    b.Navigation("Tarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Establecimiento", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("Establecimientos")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_establecimiento_empresa");

                    b.Navigation("Empresa");
                });

            modelBuilder.Entity("ApiObligatorio.Models.EstablecimientoResponsable", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Establecimiento", "Establecimiento")
                        .WithMany("Responsables")
                        .HasForeignKey("EstablecimientoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_responsable_establecimiento");

                    b.HasOne("ApiObligatorio.Models.Usuario", "Usuario")
                        .WithMany("EstablecimientosResponsables")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_responsable_usuario");

                    b.Navigation("Establecimiento");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("ApiObligatorio.Models.EvaluacionTarea", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Usuario", "EvaluadaPor")
                        .WithMany("EvaluacionesRealizadas")
                        .HasForeignKey("EvaluadaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_evaluacion_usuario");

                    b.HasOne("ApiObligatorio.Models.Tarea", "Tarea")
                        .WithMany("Evaluaciones")
                        .HasForeignKey("TareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_evaluacion_tarea");

                    b.Navigation("EvaluadaPor");

                    b.Navigation("Tarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Evento", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Campania", "Campania")
                        .WithMany("Eventos")
                        .HasForeignKey("CampaniaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_evento_campania");

                    b.HasOne("ApiObligatorio.Models.Usuario", "RegistradoPor")
                        .WithMany("EventosRegistrados")
                        .HasForeignKey("RegistradoPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_evento_registrador");

                    b.HasOne("ApiObligatorio.Models.TipoEvento", "TipoEvento")
                        .WithMany("Eventos")
                        .HasForeignKey("TipoEventoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_evento_tipo");

                    b.Navigation("Campania");

                    b.Navigation("RegistradoPor");

                    b.Navigation("TipoEvento");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Fotografia", b =>
                {
                    b.HasOne("ApiObligatorio.Models.EjecucionTarea", "EjecucionTarea")
                        .WithMany("Fotografias")
                        .HasForeignKey("EjecucionTareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_fotografia_ejecucion");

                    b.HasOne("ApiObligatorio.Models.Evento", "Evento")
                        .WithMany("Fotografias")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_fotografia_evento");

                    b.HasOne("ApiObligatorio.Models.Usuario", "TomadaPor")
                        .WithMany("FotografiasTomadas")
                        .HasForeignKey("TomadaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_fotografia_autor");

                    b.Navigation("EjecucionTarea");

                    b.Navigation("Evento");

                    b.Navigation("TomadaPor");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Insumo", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("Insumos")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_insumo_empresa");

                    b.Navigation("Empresa");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Maquinaria", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("Maquinarias")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_maquinaria_empresa");

                    b.Navigation("Empresa");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Potrero", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Establecimiento", "Establecimiento")
                        .WithMany("Potreros")
                        .HasForeignKey("EstablecimientoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_potrero_establecimiento");

                    b.Navigation("Establecimiento");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Tarea", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Campania", "Campania")
                        .WithMany("Tareas")
                        .HasForeignKey("CampaniaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tarea_campania");

                    b.HasOne("ApiObligatorio.Models.Usuario", "CerradaPor")
                        .WithMany("TareasCerradas")
                        .HasForeignKey("CerradaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_tarea_cierre");

                    b.HasOne("ApiObligatorio.Models.Contratista", "Contratista")
                        .WithMany("Tareas")
                        .HasForeignKey("ContratistaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_tarea_contratista");

                    b.HasOne("ApiObligatorio.Models.Usuario", "CreadaPor")
                        .WithMany("TareasCreadas")
                        .HasForeignKey("CreadaPorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tarea_creador");

                    b.HasOne("ApiObligatorio.Models.Evento", "EventoOrigen")
                        .WithMany("Tareas")
                        .HasForeignKey("EventoOrigenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_tarea_evento");

                    b.HasOne("ApiObligatorio.Models.TipoTarea", "TipoTarea")
                        .WithMany("Tareas")
                        .HasForeignKey("TipoTareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tarea_tipo");

                    b.Navigation("Campania");

                    b.Navigation("CerradaPor");

                    b.Navigation("Contratista");

                    b.Navigation("CreadaPor");

                    b.Navigation("EventoOrigen");

                    b.Navigation("TipoTarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.TareaInsumo", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Insumo", "Insumo")
                        .WithMany("TareasInsumos")
                        .HasForeignKey("InsumoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tareainsumo_insumo");

                    b.HasOne("ApiObligatorio.Models.Tarea", "Tarea")
                        .WithMany("Insumos")
                        .HasForeignKey("TareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tareainsumo_tarea");

                    b.Navigation("Insumo");

                    b.Navigation("Tarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.TareaMaquinaria", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Maquinaria", "Maquinaria")
                        .WithMany("TareasMaquinarias")
                        .HasForeignKey("MaquinariaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tareamaquinaria_maquinaria");

                    b.HasOne("ApiObligatorio.Models.Tarea", "Tarea")
                        .WithMany("Maquinarias")
                        .HasForeignKey("TareaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_tareamaquinaria_tarea");

                    b.Navigation("Maquinaria");

                    b.Navigation("Tarea");
                });

            modelBuilder.Entity("ApiObligatorio.Models.UsuarioRol", b =>
                {
                    b.HasOne("ApiObligatorio.Models.Empresa", "Empresa")
                        .WithMany("UsuariosRoles")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_usuariorol_empresa");

                    b.HasOne("ApiObligatorio.Models.Rol", "Rol")
                        .WithMany("UsuariosRoles")
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_usuariorol_rol");

                    b.HasOne("ApiObligatorio.Models.Usuario", "Usuario")
                        .WithMany("Roles")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_usuariorol_usuario");

                    b.Navigation("Empresa");

                    b.Navigation("Rol");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Campania", b =>
                {
                    b.Navigation("Cultivos");

                    b.Navigation("Eventos");

                    b.Navigation("Tareas");
                });

            modelBuilder.Entity("ApiObligatorio.Models.CampaniaCultivo", b =>
                {
                    b.Navigation("Cosechas");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Contratista", b =>
                {
                    b.Navigation("Tareas");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Cultivo", b =>
                {
                    b.Navigation("CampaniasCultivos");
                });

            modelBuilder.Entity("ApiObligatorio.Models.EjecucionTarea", b =>
                {
                    b.Navigation("Fotografias");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Empresa", b =>
                {
                    b.Navigation("Auditorias");

                    b.Navigation("Contratistas");

                    b.Navigation("Establecimientos");

                    b.Navigation("Insumos");

                    b.Navigation("Maquinarias");

                    b.Navigation("UsuariosRoles");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Establecimiento", b =>
                {
                    b.Navigation("Potreros");

                    b.Navigation("Responsables");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Evento", b =>
                {
                    b.Navigation("Fotografias");

                    b.Navigation("Tareas");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Insumo", b =>
                {
                    b.Navigation("TareasInsumos");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Maquinaria", b =>
                {
                    b.Navigation("TareasMaquinarias");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Potrero", b =>
                {
                    b.Navigation("Campanias");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Rol", b =>
                {
                    b.Navigation("UsuariosRoles");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Tarea", b =>
                {
                    b.Navigation("Cosecha");

                    b.Navigation("Ejecuciones");

                    b.Navigation("Evaluaciones");

                    b.Navigation("Insumos");

                    b.Navigation("Maquinarias");
                });

            modelBuilder.Entity("ApiObligatorio.Models.TipoEvento", b =>
                {
                    b.Navigation("Eventos");
                });

            modelBuilder.Entity("ApiObligatorio.Models.TipoTarea", b =>
                {
                    b.Navigation("Tareas");
                });

            modelBuilder.Entity("ApiObligatorio.Models.Usuario", b =>
                {
                    b.Navigation("Auditorias");

                    b.Navigation("EjecucionesRealizadas");

                    b.Navigation("EjecucionesRegistradas");

                    b.Navigation("EstablecimientosResponsables");

                    b.Navigation("EvaluacionesRealizadas");

                    b.Navigation("EventosRegistrados");

                    b.Navigation("FotografiasTomadas");

                    b.Navigation("Roles");

                    b.Navigation("TareasCerradas");

                    b.Navigation("TareasCreadas");
                });
#pragma warning restore 612, 618
        }
    }
}
