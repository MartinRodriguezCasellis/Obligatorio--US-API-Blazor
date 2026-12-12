using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace ApiObligatorio.Migrations
{
    public partial class InicialSiga : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cultivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cultivo", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresa", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    Ambito = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                    table.CheckConstraint("chk_rol_ambito", "Ambito IN ('Plataforma', 'Empresa')");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TipoEvento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    Categoria = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoEvento", x => x.Id);
                    table.CheckConstraint("chk_tipoevento_categoria", "Categoria IN ('Maleza', 'Plaga', 'Enfermedad', 'Climatico', 'Otro')");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TipoTarea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoTarea", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NombreCompleto = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Contratista",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    NombreORazonSocial = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    DocumentoORut = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratista", x => x.Id);
                    table.ForeignKey(
                        name: "fk_contratista_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Establecimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Ubicacion = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    SuperficieHa = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Establecimiento", x => x.Id);
                    table.CheckConstraint("chk_establecimiento_latitud", "Latitud BETWEEN -90 AND 90");
                    table.CheckConstraint("chk_establecimiento_longitud", "Longitud BETWEEN -180 AND 180");
                    table.CheckConstraint("chk_establecimiento_punto", "(Latitud IS NULL AND Longitud IS NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");
                    table.CheckConstraint("chk_establecimiento_superficie", "SuperficieHa > 0");
                    table.ForeignKey(
                        name: "fk_establecimiento_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Insumo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    UnidadMedida = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insumo", x => x.Id);
                    table.ForeignKey(
                        name: "fk_insumo_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Maquinaria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Identificacion = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maquinaria", x => x.Id);
                    table.ForeignKey(
                        name: "fk_maquinaria_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: true),
                    FechaHoraCambio = table.Column<DateTime>(type: "datetime", nullable: false),
                    Entidad = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    ClaveRegistro = table.Column<string>(type: "json", nullable: false),
                    Accion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Cambios = table.Column<string>(type: "json", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => x.Id);
                    table.CheckConstraint("chk_auditoria_accion", "Accion IN ('Alta', 'Modificacion', 'Inactivacion', 'Reactivacion')");
                    table.ForeignKey(
                        name: "fk_auditoria_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_auditoria_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UsuarioRol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioRol", x => x.Id);
                    table.ForeignKey(
                        name: "fk_usuariorol_empresa",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_usuariorol_rol",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_usuariorol_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EstablecimientoResponsable",
                columns: table => new
                {
                    EstablecimientoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstablecimientoResponsable", x => new { x.EstablecimientoId, x.UsuarioId });
                    table.ForeignKey(
                        name: "fk_responsable_establecimiento",
                        column: x => x.EstablecimientoId,
                        principalTable: "Establecimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_responsable_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Potrero",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EstablecimientoId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    LimitesGeoJson = table.Column<string>(type: "json", nullable: false),
                    SuperficieHa = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Potrero", x => x.Id);
                    table.CheckConstraint("chk_potrero_superficie", "SuperficieHa > 0");
                    table.ForeignKey(
                        name: "fk_potrero_establecimiento",
                        column: x => x.EstablecimientoId,
                        principalTable: "Establecimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Campania",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    PotreroId = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campania", x => x.Id);
                    table.CheckConstraint("chk_campania_fechas", "FechaFin IS NULL OR FechaFin >= FechaInicio");
                    table.ForeignKey(
                        name: "fk_campania_potrero",
                        column: x => x.PotreroId,
                        principalTable: "Potrero",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CampaniaCultivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CampaniaId = table.Column<int>(type: "int", nullable: false),
                    CultivoId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false, defaultValue: "EnCurso"),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: true),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaniaCultivo", x => x.Id);
                    table.CheckConstraint("chk_campaniacultivo_estado", "Estado IN ('EnCurso', 'Cosechado', 'Perdido')");
                    table.CheckConstraint("chk_campaniacultivo_fin", "(Estado = 'EnCurso' AND FechaFin IS NULL) OR (Estado IN ('Cosechado', 'Perdido') AND FechaFin IS NOT NULL)");
                    table.ForeignKey(
                        name: "fk_campaniacultivo_campania",
                        column: x => x.CampaniaId,
                        principalTable: "Campania",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_campaniacultivo_cultivo",
                        column: x => x.CultivoId,
                        principalTable: "Cultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Evento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CampaniaId = table.Column<int>(type: "int", nullable: false),
                    TipoEventoId = table.Column<int>(type: "int", nullable: false),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraOcurrencia = table.Column<DateTime>(type: "datetime", nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evento", x => x.Id);
                    table.CheckConstraint("chk_evento_latitud", "Latitud BETWEEN -90 AND 90");
                    table.CheckConstraint("chk_evento_longitud", "Longitud BETWEEN -180 AND 180");
                    table.CheckConstraint("chk_evento_version", "Version >= 1");
                    table.ForeignKey(
                        name: "fk_evento_campania",
                        column: x => x.CampaniaId,
                        principalTable: "Campania",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evento_registrador",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evento_tipo",
                        column: x => x.TipoEventoId,
                        principalTable: "TipoEvento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Tarea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CampaniaId = table.Column<int>(type: "int", nullable: false),
                    EventoOrigenId = table.Column<int>(type: "int", nullable: true),
                    TipoTareaId = table.Column<int>(type: "int", nullable: false),
                    ContratistaId = table.Column<int>(type: "int", nullable: true),
                    CreadaPorId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraCreacion = table.Column<DateTime>(type: "datetime", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    SuperficieObjetivoHa = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: true),
                    Estado = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false, defaultValue: "Pendiente"),
                    CerradaPorId = table.Column<int>(type: "int", nullable: true),
                    FechaHoraCierre = table.Column<DateTime>(type: "datetime", nullable: true),
                    CostoTotal = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarea", x => x.Id);
                    table.CheckConstraint("chk_tarea_cierre", "((Estado IN ('Pendiente', 'EnCurso')) AND CerradaPorId IS NULL AND FechaHoraCierre IS NULL) OR ((Estado IN ('Realizada', 'Cancelada')) AND CerradaPorId IS NOT NULL AND FechaHoraCierre IS NOT NULL AND CostoTotal IS NOT NULL)");
                    table.CheckConstraint("chk_tarea_costo", "CostoTotal IS NULL OR CostoTotal >= 0");
                    table.CheckConstraint("chk_tarea_estado", "Estado IN ('Pendiente', 'EnCurso', 'Realizada', 'Cancelada')");
                    table.CheckConstraint("chk_tarea_fechas", "FechaHoraCierre IS NULL OR FechaHoraCierre >= FechaHoraCreacion");
                    table.CheckConstraint("chk_tarea_latitud", "Latitud BETWEEN -90 AND 90");
                    table.CheckConstraint("chk_tarea_longitud", "Longitud BETWEEN -180 AND 180");
                    table.CheckConstraint("chk_tarea_superficie", "SuperficieObjetivoHa IS NULL OR SuperficieObjetivoHa > 0");
                    table.CheckConstraint("chk_tarea_ubicacion", "(Latitud IS NULL AND Longitud IS NULL AND EventoOrigenId IS NOT NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");
                    table.CheckConstraint("chk_tarea_version", "Version >= 1");
                    table.ForeignKey(
                        name: "fk_tarea_campania",
                        column: x => x.CampaniaId,
                        principalTable: "Campania",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tarea_cierre",
                        column: x => x.CerradaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tarea_contratista",
                        column: x => x.ContratistaId,
                        principalTable: "Contratista",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tarea_creador",
                        column: x => x.CreadaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tarea_evento",
                        column: x => x.EventoOrigenId,
                        principalTable: "Evento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tarea_tipo",
                        column: x => x.TipoTareaId,
                        principalTable: "TipoTarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cosecha",
                columns: table => new
                {
                    TareaId = table.Column<int>(type: "int", nullable: false),
                    CampaniaCultivoId = table.Column<int>(type: "int", nullable: false),
                    ProduccionKg = table.Column<decimal>(type: "decimal(14,3)", precision: 14, scale: 3, nullable: false),
                    SuperficieCosechadaHa = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    Destino = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cosecha", x => x.TareaId);
                    table.CheckConstraint("chk_cosecha_destino", "Destino IN ('Grano', 'Silo', 'Fardo', 'Otro')");
                    table.CheckConstraint("chk_cosecha_produccion", "ProduccionKg >= 0");
                    table.CheckConstraint("chk_cosecha_superficie", "SuperficieCosechadaHa > 0");
                    table.ForeignKey(
                        name: "fk_cosecha_campaniacultivo",
                        column: x => x.CampaniaCultivoId,
                        principalTable: "CampaniaCultivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cosecha_tarea",
                        column: x => x.TareaId,
                        principalTable: "Tarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EjecucionTarea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    TareaId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraRealizacion = table.Column<DateTime>(type: "datetime", nullable: false),
                    RealizadaPorId = table.Column<int>(type: "int", nullable: true),
                    RegistradaPorId = table.Column<int>(type: "int", nullable: false),
                    SuperficieTrabajadaHa = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: true),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EjecucionTarea", x => x.Id);
                    table.CheckConstraint("chk_ejecucion_superficie", "SuperficieTrabajadaHa IS NULL OR SuperficieTrabajadaHa > 0");
                    table.CheckConstraint("chk_ejecucion_version", "Version >= 1");
                    table.ForeignKey(
                        name: "fk_ejecucion_ejecutor",
                        column: x => x.RealizadaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ejecucion_registrador",
                        column: x => x.RegistradaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ejecucion_tarea",
                        column: x => x.TareaId,
                        principalTable: "Tarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EvaluacionTarea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    TareaId = table.Column<int>(type: "int", nullable: false),
                    EvaluadaPorId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraEvaluacion = table.Column<DateTime>(type: "datetime", nullable: false),
                    Resultado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionTarea", x => x.Id);
                    table.CheckConstraint("chk_evaluacion_resultado", "Resultado IN ('Resuelto', 'Parcial', 'NoResuelto', 'NoConcluyente')");
                    table.ForeignKey(
                        name: "fk_evaluacion_tarea",
                        column: x => x.TareaId,
                        principalTable: "Tarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluacion_usuario",
                        column: x => x.EvaluadaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TareaInsumo",
                columns: table => new
                {
                    TareaId = table.Column<int>(type: "int", nullable: false),
                    InsumoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(14,3)", precision: 14, scale: 3, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareaInsumo", x => new { x.TareaId, x.InsumoId });
                    table.CheckConstraint("chk_tareainsumo_cantidad", "Cantidad > 0");
                    table.ForeignKey(
                        name: "fk_tareainsumo_insumo",
                        column: x => x.InsumoId,
                        principalTable: "Insumo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tareainsumo_tarea",
                        column: x => x.TareaId,
                        principalTable: "Tarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TareaMaquinaria",
                columns: table => new
                {
                    TareaId = table.Column<int>(type: "int", nullable: false),
                    MaquinariaId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareaMaquinaria", x => new { x.TareaId, x.MaquinariaId });
                    table.ForeignKey(
                        name: "fk_tareamaquinaria_maquinaria",
                        column: x => x.MaquinariaId,
                        principalTable: "Maquinaria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tareamaquinaria_tarea",
                        column: x => x.TareaId,
                        principalTable: "Tarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Fotografia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EventoId = table.Column<int>(type: "int", nullable: true),
                    EjecucionTareaId = table.Column<int>(type: "int", nullable: true),
                    TomadaPorId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraToma = table.Column<DateTime>(type: "datetime", nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitud = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    ClaveArchivo = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fotografia", x => x.Id);
                    table.CheckConstraint("chk_fotografia_contexto_exclusivo", "(EventoId IS NOT NULL AND EjecucionTareaId IS NULL) OR (EventoId IS NULL AND EjecucionTareaId IS NOT NULL)");
                    table.CheckConstraint("chk_fotografia_latitud", "Latitud BETWEEN -90 AND 90");
                    table.CheckConstraint("chk_fotografia_longitud", "Longitud BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "fk_fotografia_autor",
                        column: x => x.TomadaPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_fotografia_ejecucion",
                        column: x => x.EjecucionTareaId,
                        principalTable: "EjecucionTarea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_fotografia_evento",
                        column: x => x.EventoId,
                        principalTable: "Evento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_auditoria_empresa_fecha",
                table: "Auditoria",
                columns: new[] { "EmpresaId", "FechaHoraCambio" });

            migrationBuilder.CreateIndex(
                name: "ix_auditoria_usuario_fecha",
                table: "Auditoria",
                columns: new[] { "UsuarioId", "FechaHoraCambio" });

            migrationBuilder.CreateIndex(
                name: "ix_campania_potrero_inicio",
                table: "Campania",
                columns: new[] { "PotreroId", "FechaInicio" });

            migrationBuilder.CreateIndex(
                name: "IX_CampaniaCultivo_CultivoId",
                table: "CampaniaCultivo",
                column: "CultivoId");

            migrationBuilder.CreateIndex(
                name: "uq_campaniacultivo",
                table: "CampaniaCultivo",
                columns: new[] { "CampaniaId", "CultivoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_contratista_empresa_documento",
                table: "Contratista",
                columns: new[] { "EmpresaId", "DocumentoORut" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cosecha_campaniacultivo",
                table: "Cosecha",
                column: "CampaniaCultivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cultivo_Nombre",
                table: "Cultivo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ejecucion_tarea_fecha",
                table: "EjecucionTarea",
                columns: new[] { "TareaId", "FechaHoraRealizacion" });

            migrationBuilder.CreateIndex(
                name: "IX_EjecucionTarea_RealizadaPorId",
                table: "EjecucionTarea",
                column: "RealizadaPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EjecucionTarea_RegistradaPorId",
                table: "EjecucionTarea",
                column: "RegistradaPorId");

            migrationBuilder.CreateIndex(
                name: "ix_establecimiento_empresa_nombre",
                table: "Establecimiento",
                columns: new[] { "EmpresaId", "Nombre" });

            migrationBuilder.CreateIndex(
                name: "ix_responsable_usuario",
                table: "EstablecimientoResponsable",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "ix_evaluacion_tarea_fecha",
                table: "EvaluacionTarea",
                columns: new[] { "TareaId", "FechaHoraEvaluacion" });

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionTarea_EvaluadaPorId",
                table: "EvaluacionTarea",
                column: "EvaluadaPorId");

            migrationBuilder.CreateIndex(
                name: "ix_evento_campania_fecha",
                table: "Evento",
                columns: new[] { "CampaniaId", "FechaHoraOcurrencia" });

            migrationBuilder.CreateIndex(
                name: "IX_Evento_RegistradoPorId",
                table: "Evento",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "ix_evento_tipo_fecha",
                table: "Evento",
                columns: new[] { "TipoEventoId", "FechaHoraOcurrencia" });

            migrationBuilder.CreateIndex(
                name: "IX_Fotografia_ClaveArchivo",
                table: "Fotografia",
                column: "ClaveArchivo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fotografia_ejecucion",
                table: "Fotografia",
                column: "EjecucionTareaId");

            migrationBuilder.CreateIndex(
                name: "ix_fotografia_evento",
                table: "Fotografia",
                column: "EventoId");

            migrationBuilder.CreateIndex(
                name: "IX_Fotografia_TomadaPorId",
                table: "Fotografia",
                column: "TomadaPorId");

            migrationBuilder.CreateIndex(
                name: "uq_insumo_empresa_nombre_unidad",
                table: "Insumo",
                columns: new[] { "EmpresaId", "Nombre", "UnidadMedida" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_maquinaria_empresa_identificacion",
                table: "Maquinaria",
                columns: new[] { "EmpresaId", "Identificacion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_potrero_establecimiento_nombre",
                table: "Potrero",
                columns: new[] { "EstablecimientoId", "Nombre" });

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Nombre",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tarea_campania_estado",
                table: "Tarea",
                columns: new[] { "CampaniaId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_Tarea_CerradaPorId",
                table: "Tarea",
                column: "CerradaPorId");

            migrationBuilder.CreateIndex(
                name: "ix_tarea_contratista",
                table: "Tarea",
                column: "ContratistaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarea_CreadaPorId",
                table: "Tarea",
                column: "CreadaPorId");

            migrationBuilder.CreateIndex(
                name: "ix_tarea_evento",
                table: "Tarea",
                column: "EventoOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarea_TipoTareaId",
                table: "Tarea",
                column: "TipoTareaId");

            migrationBuilder.CreateIndex(
                name: "ix_tareainsumo_insumo",
                table: "TareaInsumo",
                column: "InsumoId");

            migrationBuilder.CreateIndex(
                name: "ix_tareamaquinaria_maquinaria",
                table: "TareaMaquinaria",
                column: "MaquinariaId");

            migrationBuilder.CreateIndex(
                name: "uq_tipoevento_categoria_nombre",
                table: "TipoEvento",
                columns: new[] { "Categoria", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoTarea_Codigo",
                table: "TipoTarea",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoTarea_Nombre",
                table: "TipoTarea",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Email",
                table: "Usuario",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuariorol_empresa_usuario",
                table: "UsuarioRol",
                columns: new[] { "EmpresaId", "UsuarioId" });

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_RolId",
                table: "UsuarioRol",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_UsuarioId",
                table: "UsuarioRol",
                column: "UsuarioId");

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX `uq_usuariorol_ambito`
                ON `UsuarioRol` (`UsuarioId`, `RolId`, (COALESCE(`EmpresaId`, 0)));
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX `uq_campania_abierta_por_potrero`
                ON `Campania` ((CASE WHEN `Activo` = TRUE AND `FechaFin` IS NULL
                    THEN `PotreroId` ELSE NULL END));
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX `uq_usuariorol_ambito` ON `UsuarioRol`;");
            migrationBuilder.Sql("DROP INDEX `uq_campania_abierta_por_potrero` ON `Campania`;");

            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropTable(
                name: "Cosecha");

            migrationBuilder.DropTable(
                name: "EstablecimientoResponsable");

            migrationBuilder.DropTable(
                name: "EvaluacionTarea");

            migrationBuilder.DropTable(
                name: "Fotografia");

            migrationBuilder.DropTable(
                name: "TareaInsumo");

            migrationBuilder.DropTable(
                name: "TareaMaquinaria");

            migrationBuilder.DropTable(
                name: "UsuarioRol");

            migrationBuilder.DropTable(
                name: "CampaniaCultivo");

            migrationBuilder.DropTable(
                name: "EjecucionTarea");

            migrationBuilder.DropTable(
                name: "Insumo");

            migrationBuilder.DropTable(
                name: "Maquinaria");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Cultivo");

            migrationBuilder.DropTable(
                name: "Tarea");

            migrationBuilder.DropTable(
                name: "Contratista");

            migrationBuilder.DropTable(
                name: "Evento");

            migrationBuilder.DropTable(
                name: "TipoTarea");

            migrationBuilder.DropTable(
                name: "Campania");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "TipoEvento");

            migrationBuilder.DropTable(
                name: "Potrero");

            migrationBuilder.DropTable(
                name: "Establecimiento");

            migrationBuilder.DropTable(
                name: "Empresa");
        }
    }
}
