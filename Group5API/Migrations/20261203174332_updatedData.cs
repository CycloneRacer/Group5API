using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group5API.Migrations
{
    /// <inheritdoc />
    public partial class updatedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "favSnack2",
                table: "Snacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Snacks",
                keyColumn: "ID",
                keyValue: 1,
                column: "favSnack2",
                value: "Snickers");

            migrationBuilder.UpdateData(
                table: "Snacks",
                keyColumn: "ID",
                keyValue: 2,
                column: "favSnack2",
                value: "M&M's");

            migrationBuilder.UpdateData(
                table: "Snacks",
                keyColumn: "ID",
                keyValue: 3,
                column: "favSnack2",
                value: "Reese's Pieces");

            migrationBuilder.UpdateData(
                table: "Snacks",
                keyColumn: "ID",
                keyValue: 4,
                column: "favSnack2",
                value: "Twix");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "favSnack2",
                table: "Snacks");
        }
    }
}
