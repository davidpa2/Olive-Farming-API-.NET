using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OliveFamingAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedOliveTickets2526 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "OliveTicket",
                columns: new[] { "Id", "AcidityPercentage", "Date", "Description", "Efficiency", "Grease", "Kilograms", "OliveTrees", "Product", "SeasonId", "State", "TicketNumber", "TotalOil", "UserId", "Variety" },
                values: new object[,]
                {
                    { -6015, 0.42999999999999999, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.23, 46.130000000000003, 241.0, 0, "IGC Suelo", 105, "Suelo", 4992, 53.57, 1, "Picual" },
                    { -6014, 0.37, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.0, 38.210000000000001, 380.0, 0, "IGC Enero", 105, "Árbol", 4805, 64.599999999999994, 1, "Picual" },
                    { -6013, 0.20999999999999999, new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.25, 46.409999999999997, 903.0, 0, "IGC Enero", 105, "Árbol", 4798, 200.91999999999999, 1, "Picual" },
                    { -6012, 0.23999999999999999, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.079999999999998, 44.659999999999997, 685.0, 0, "IGC Suelo", 105, "Suelo", 4691, 144.40000000000001, 1, "Picual" },
                    { -6011, 0.34999999999999998, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.329999999999998, 43.659999999999997, 473.0, 0, "IGC Suelo", 105, "Suelo", 4515, 100.89, 1, "Picual" },
                    { -6010, 0.28999999999999998, new DateTime(2025, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.789999999999999, 44.82, 770.0, 0, "IGC Suelo", 105, "Suelo", 4386, 160.08000000000001, 1, "Picual" },
                    { -6009, 0.17999999999999999, new DateTime(2025, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.030000000000001, 39.039999999999999, 675.0, 0, "IGC Diciembre", 105, "Árbol", 4115, 121.7, 1, "Picual" },
                    { -6008, 0.55000000000000004, new DateTime(2025, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.449999999999999, 43.439999999999998, 573.0, 0, "IGC Suelo", 105, "Suelo", 3976, 99.989999999999995, 1, "Picual" },
                    { -6007, 0.23000000000000001, new DateTime(2025, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.170000000000002, 43.509999999999998, 375.0, 0, "IGC Suelo", 105, "Suelo", 3482, 68.140000000000001, 1, "Picual" },
                    { -6006, 0.23999999999999999, new DateTime(2025, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.41, 44.729999999999997, 361.0, 0, "IGC Diciembre", 105, "Árbol", 3219, 66.459999999999994, 1, "Picual" },
                    { -6005, 0.19, new DateTime(2025, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.41, 45.229999999999997, 425.0, 0, "IGC Diciembre", 105, "Árbol", 2582, 78.239999999999995, 1, "Picual" },
                    { -6004, 0.37, new DateTime(2025, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.620000000000001, 43.850000000000001, 629.0, 0, "IGC Diciembre", 105, "Árbol", 2412, 110.83, 1, "Picual" },
                    { -6003, 0.25, new DateTime(2025, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.219999999999999, 48.18, 472.0, 0, "IGC Noviembre", 105, "Árbol", 1937, 90.719999999999999, 1, "Picual" },
                    { -6002, 0.27000000000000002, new DateTime(2025, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.76, 42.979999999999997, 501.0, 0, "IGC Noviembre", 105, "Árbol", 1357, 78.959999999999994, 1, "Picual" },
                    { -6001, 0.42999999999999999, new DateTime(2025, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.85, 40.979999999999997, 598.0, 0, "IGC Diciembre", 105, "Árbol", 1297, 94.780000000000001, 1, "Picual" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6015);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6014);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6013);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6012);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6011);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6010);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6001);
        }
    }
}
