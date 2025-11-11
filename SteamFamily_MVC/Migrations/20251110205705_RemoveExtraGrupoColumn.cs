using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamFamily_MVC.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExtraGrupoColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Miembros_gruposFamiliares_GrupoFamiliaridGrupo",
                table: "Miembros");

            migrationBuilder.DropIndex(
                name: "IX_Miembros_GrupoFamiliaridGrupo",
                table: "Miembros");

            migrationBuilder.DropColumn(
                name: "GrupoFamiliaridGrupo",
                table: "Miembros");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GrupoFamiliaridGrupo",
                table: "Miembros",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Miembros_GrupoFamiliaridGrupo",
                table: "Miembros",
                column: "GrupoFamiliaridGrupo");

            migrationBuilder.AddForeignKey(
                name: "FK_Miembros_gruposFamiliares_GrupoFamiliaridGrupo",
                table: "Miembros",
                column: "GrupoFamiliaridGrupo",
                principalTable: "gruposFamiliares",
                principalColumn: "idGrupo");
        }
    }
}
