using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OliveFamingAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHistoricalOliveTreesAndDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6015,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Terminar al suelo arriba del todo", 16 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6014,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Terminar vuelo por debajo de la piscina", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6013,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Delante de la casa y piscina", 23 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6012,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Hasta los palos y alrededor", 26 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6011,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Justo por encima del camino", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6010,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar hacia arriba", 26 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6009,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Justo por encima del camino", 14 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6008,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Bajo nave, terminar suelo huerta y algunos delante casa (suelo)", 31 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6007,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Río (suelo)", 22 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6006,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Casi en el río", 35 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6005,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Bajar peral", 27 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6004,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Huerta abajo a la altura del peral", 30 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6003,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar huerta abajo", 22 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6002,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar huerta abajo", 30 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6001,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Comienzo grada discos abajo", 27 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5027,
                column: "Description",
                value: "Suelo de los últimos olivos");

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5026,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Terminar arriba vuelo", 27 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5025,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Palos y arriba", 23 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5024,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar encima del camino", 13 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5023,
                column: "Description",
                value: "Suelo de encima del camino");

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5022,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar encima del camino", 15 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5021,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Comenzar por encima del camino", 12 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5020,
                column: "Description",
                value: "Suelo de toda la huerta");

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5019,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Terminar bajo casa", 27 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5018,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Terminar en el río", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5017,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 23 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5016,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 14 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5015,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 9 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5014,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 9 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5013,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 13 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5012,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 7 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5011,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta, altura peral", 12 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5010,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5009,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 10 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5008,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5007,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 11 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5006,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 15 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5005,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Continuar con la huerta", 12 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5004,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Alrededor de la casa", 17 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5003,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Bajo grada discos", 10 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5002,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Zona huerto", 14 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5001,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { "Comienzo delante de la casa", 19 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4007,
                column: "OliveTrees",
                value: 48);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4006,
                column: "OliveTrees",
                value: 41);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4005,
                column: "OliveTrees",
                value: 64);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4004,
                column: "OliveTrees",
                value: 16);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4003,
                column: "OliveTrees",
                value: 41);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4002,
                column: "OliveTrees",
                value: 39);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4001,
                column: "OliveTrees",
                value: 60);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3016,
                column: "OliveTrees",
                value: 46);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3015,
                column: "OliveTrees",
                value: 49);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3014,
                column: "OliveTrees",
                value: 19);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3012,
                column: "OliveTrees",
                value: 22);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3011,
                column: "OliveTrees",
                value: 28);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3010,
                column: "OliveTrees",
                value: 18);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3009,
                column: "OliveTrees",
                value: 17);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3008,
                column: "OliveTrees",
                value: 12);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3007,
                column: "OliveTrees",
                value: 11);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3006,
                column: "OliveTrees",
                value: 16);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3005,
                column: "OliveTrees",
                value: 19);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3004,
                column: "OliveTrees",
                value: 13);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3003,
                column: "OliveTrees",
                value: 12);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3002,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3001,
                column: "OliveTrees",
                value: 31);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2013,
                column: "OliveTrees",
                value: 13);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2012,
                column: "OliveTrees",
                value: 24);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2011,
                column: "OliveTrees",
                value: 21);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2010,
                column: "OliveTrees",
                value: 21);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2009,
                column: "OliveTrees",
                value: 18);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2008,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2007,
                column: "OliveTrees",
                value: 31);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2006,
                column: "OliveTrees",
                value: 29);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2005,
                column: "OliveTrees",
                value: 19);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2004,
                column: "OliveTrees",
                value: 22);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2003,
                column: "OliveTrees",
                value: 19);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2002,
                column: "OliveTrees",
                value: 28);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2001,
                column: "OliveTrees",
                value: 34);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1026,
                columns: new[] { "Description", "State" },
                values: new object[] { "21 suelo", "Suelo" });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1025,
                column: "OliveTrees",
                value: 21);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1024,
                column: "OliveTrees",
                value: 15);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1023,
                column: "OliveTrees",
                value: 18);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1022,
                columns: new[] { "Description", "State" },
                values: new object[] { "12 suelo", "Suelo" });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1021,
                column: "OliveTrees",
                value: 17);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1020,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1019,
                column: "OliveTrees",
                value: 16);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1018,
                column: "OliveTrees",
                value: 22);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1017,
                column: "OliveTrees",
                value: 16);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1016,
                column: "OliveTrees",
                value: 10);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1015,
                column: "OliveTrees",
                value: 16);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1014,
                column: "OliveTrees",
                value: 11);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1013,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1012,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1011,
                column: "OliveTrees",
                value: 18);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1010,
                column: "OliveTrees",
                value: 10);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1009,
                column: "OliveTrees",
                value: 10);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1008,
                column: "OliveTrees",
                value: 8);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1007,
                column: "OliveTrees",
                value: 9);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1006,
                column: "OliveTrees",
                value: 10);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1005,
                column: "OliveTrees",
                value: 12);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1004,
                column: "OliveTrees",
                value: 12);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1003,
                column: "OliveTrees",
                value: 12);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1002,
                column: "OliveTrees",
                value: 11);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1001,
                column: "OliveTrees",
                value: 17);

            migrationBuilder.InsertData(
                table: "OliveTicket",
                columns: new[] { "Id", "AcidityPercentage", "Date", "Description", "Efficiency", "Grease", "Kilograms", "OliveTrees", "Product", "SeasonId", "State", "TicketNumber", "TotalOil", "UserId", "Variety" },
                values: new object[,]
                {
                    { -4009, 0.0, new DateTime(2023, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Viaje al molino para aceite propio", 12.109999999999999, 0.0, 677.0, 26, "Molino", 103, "Árbol", 0, 81.980000000000004, 1, "Picual" },
                    { -1027, 0.0, new DateTime(2021, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Molino: 4 picudos (22.22%), 4 marteños (22.22%), 10 lucentinos (55.55%), resto lucentinos pequeños", 10.9, 0.0, 588.0, 21, "Molino", 100, "Árbol", 0, 64.090000000000003, 1, "Mezcla" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1027);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6015,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6014,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6013,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6012,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6011,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6010,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6009,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6008,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6007,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6006,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6005,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6004,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6003,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6002,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -6001,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5027,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5026,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5025,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5024,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5023,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5022,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5021,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5020,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5019,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5018,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5017,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5016,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5015,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5014,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5013,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5012,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5011,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5010,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5009,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5008,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5007,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5006,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5005,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5004,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5003,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5002,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5001,
                columns: new[] { "Description", "OliveTrees" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4007,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4006,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4005,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4004,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4003,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4002,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4001,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3016,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3015,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3014,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3012,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3011,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3010,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3009,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3008,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3007,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3006,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3005,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3004,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3003,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3002,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3001,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2013,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2012,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2011,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2010,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2009,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2008,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2007,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2006,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2005,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2004,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2003,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2002,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2001,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1026,
                columns: new[] { "Description", "State" },
                values: new object[] { null, "Árbol" });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1025,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1024,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1023,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1022,
                columns: new[] { "Description", "State" },
                values: new object[] { null, "Árbol" });

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1021,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1020,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1019,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1018,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1017,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1016,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1015,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1014,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1013,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1012,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1011,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1010,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1009,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1008,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1007,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1006,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1005,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1004,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1003,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1002,
                column: "OliveTrees",
                value: 0);

            migrationBuilder.UpdateData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1001,
                column: "OliveTrees",
                value: 0);
        }
    }
}
