using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTracking.server.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class i_added_cargo_situation_column_in_the_cargoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cargoSituationEnum",
                table: "Cargos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cargoSituationEnum",
                table: "Cargos");
        }
    }
}
