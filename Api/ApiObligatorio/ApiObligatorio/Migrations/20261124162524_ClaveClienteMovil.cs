using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiObligatorio.Migrations
{
    public partial class ClaveClienteMovil : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ClaveCliente",
                table: "Fotografia",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClaveCliente",
                table: "Evento",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClaveCliente",
                table: "EjecucionTarea",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "uq_fotografia_clave_cliente",
                table: "Fotografia",
                columns: new[] { "ClaveCliente", "TomadaPorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_evento_clave_cliente",
                table: "Evento",
                columns: new[] { "ClaveCliente", "RegistradoPorId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_ejecucion_clave_cliente",
                table: "EjecucionTarea",
                columns: new[] { "ClaveCliente", "RegistradaPorId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uq_fotografia_clave_cliente",
                table: "Fotografia");

            migrationBuilder.DropIndex(
                name: "uq_evento_clave_cliente",
                table: "Evento");

            migrationBuilder.DropIndex(
                name: "uq_ejecucion_clave_cliente",
                table: "EjecucionTarea");

            migrationBuilder.DropColumn(
                name: "ClaveCliente",
                table: "Fotografia");

            migrationBuilder.DropColumn(
                name: "ClaveCliente",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "ClaveCliente",
                table: "EjecucionTarea");
        }
    }
}
