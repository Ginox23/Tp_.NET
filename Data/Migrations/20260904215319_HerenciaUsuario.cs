using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class HerenciaUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    IdEspecialidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEspecialidad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.IdEspecialidad);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    NroMatricula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NombreMedico = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApellidoMedico = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TelefonoMedico = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    IdEspecialidad = table.Column<int>(type: "int", nullable: true),
                    NombrePaciente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApellidoPaciente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DireccionPaciente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TelefonoPaciente = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    EmailPaciente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaNacPaciente = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DniPaciente = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    FechaAltaPaciente = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Especialidades_IdEspecialidad",
                        column: x => x.IdEspecialidad,
                        principalTable: "Especialidades",
                        principalColumn: "IdEspecialidad",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Atenciones",
                columns: table => new
                {
                    IdAtencion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaAtencion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraAtencion = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    NroIngresoAtencion = table.Column<int>(type: "int", nullable: false),
                    IdPaciente = table.Column<int>(type: "int", nullable: false),
                    IdMedico = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atenciones", x => x.IdAtencion);
                    table.ForeignKey(
                        name: "FK_Atenciones_Usuarios_IdMedico",
                        column: x => x.IdMedico,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Atenciones_Usuarios_IdPaciente",
                        column: x => x.IdPaciente,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Atenciones_IdMedico",
                table: "Atenciones",
                column: "IdMedico");

            migrationBuilder.CreateIndex(
                name: "IX_Atenciones_IdPaciente",
                table: "Atenciones",
                column: "IdPaciente");

            migrationBuilder.CreateIndex(
                name: "IX_Especialidades_NombreEspecialidad",
                table: "Especialidades",
                column: "NombreEspecialidad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_DniPaciente",
                table: "Usuarios",
                column: "DniPaciente",
                unique: true,
                filter: "[DniPaciente] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_EmailPaciente",
                table: "Usuarios",
                column: "EmailPaciente",
                unique: true,
                filter: "[EmailPaciente] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdEspecialidad",
                table: "Usuarios",
                column: "IdEspecialidad");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NroMatricula",
                table: "Usuarios",
                column: "NroMatricula",
                unique: true,
                filter: "[NroMatricula] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Atenciones");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Especialidades");
        }
    }
}
