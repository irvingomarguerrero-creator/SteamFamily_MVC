using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamFamily_MVC.Migrations
{
    /// <inheritdoc />
    public partial class RenameTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "aportes",
                newName: "Aportes");

            migrationBuilder.RenameTable(
                name: "gruposFamiliares",
                newName: "GruposFamiliares");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
