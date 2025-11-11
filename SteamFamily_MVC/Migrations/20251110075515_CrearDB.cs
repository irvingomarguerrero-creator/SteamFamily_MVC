using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamFamily_MVC.Migrations
{
    /// <inheritdoc />
    public partial class CrearDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "gruposFamiliares",
                columns: table => new
                {
                    idGrupo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gruposFamiliares", x => x.idGrupo);
                });

            migrationBuilder.CreateTable(
                name: "Juegos",
                columns: table => new
                {
                    idJuego = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Editor = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Peso = table.Column<decimal>(type: "Decimal(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Juegos", x => x.idJuego);
                });

            migrationBuilder.CreateTable(
                name: "Miembros",
                columns: table => new
                {
                    idMiembro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    ApePat = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    ApeMat = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Usuario = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    CodigoSteam = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    idGrupo = table.Column<int>(type: "int", nullable: false),
                    GrupoFamiliaridGrupo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Miembros", x => x.idMiembro);
                    table.ForeignKey(
                        name: "FK_Miembros_gruposFamiliares_GrupoFamiliaridGrupo",
                        column: x => x.GrupoFamiliaridGrupo,
                        principalTable: "gruposFamiliares",
                        principalColumn: "idGrupo");
                    table.ForeignKey(
                        name: "FK_Miembros_gruposFamiliares_idGrupo",
                        column: x => x.idGrupo,
                        principalTable: "gruposFamiliares",
                        principalColumn: "idGrupo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "aportes",
                columns: table => new
                {
                    idAporte = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaDeAdquisicion = table.Column<DateTime>(type: "DateTime", nullable: false),
                    idMiembro = table.Column<int>(type: "int", nullable: false),
                    idJuego = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aportes", x => x.idAporte);
                    table.ForeignKey(
                        name: "FK_aportes_Juegos_idJuego",
                        column: x => x.idJuego,
                        principalTable: "Juegos",
                        principalColumn: "idJuego",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_aportes_Miembros_idMiembro",
                        column: x => x.idMiembro,
                        principalTable: "Miembros",
                        principalColumn: "idMiembro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aportes_idJuego",
                table: "aportes",
                column: "idJuego");

            migrationBuilder.CreateIndex(
                name: "IX_aportes_idMiembro",
                table: "aportes",
                column: "idMiembro");

            migrationBuilder.CreateIndex(
                name: "IX_Miembros_GrupoFamiliaridGrupo",
                table: "Miembros",
                column: "GrupoFamiliaridGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_Miembros_idGrupo",
                table: "Miembros",
                column: "idGrupo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aportes");

            migrationBuilder.DropTable(
                name: "Juegos");

            migrationBuilder.DropTable(
                name: "Miembros");

            migrationBuilder.DropTable(
                name: "gruposFamiliares");
        }
    }
}
