using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OliveFamingAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddVarietyAndDescriptionToOliveTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "OliveTicket",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Variety",
                table: "OliveTicket",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "OliveTicket");

            migrationBuilder.DropColumn(
                name: "Variety",
                table: "OliveTicket");
        }
    }
}
