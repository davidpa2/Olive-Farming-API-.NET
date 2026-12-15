using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OliveFamingAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedHistoricalOliveTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "OliveTicket",
                columns: new[] { "Id", "AcidityPercentage", "Date", "Description", "Efficiency", "Grease", "Kilograms", "OliveTrees", "Product", "SeasonId", "State", "TicketNumber", "TotalOil", "UserId", "Variety" },
                values: new object[,]
                {
                    { -5027, 1.49, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.829999999999998, 39.240000000000002, 273.0, 0, "IGC Suelo", 104, "Suelo", 7321, 62.329999999999998, 1, "Picual" },
                    { -5026, 0.51000000000000001, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.780000000000001, 37.619999999999997, 527.0, 0, "IGC Enero", 104, "Árbol", 7259, 109.51000000000001, 1, "Picual" },
                    { -5025, 0.62, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.280000000000001, 38.0, 1119.0, 0, "IGC Enero", 104, "Árbol", 7228, 238.12, 1, "Picual" },
                    { -5024, 0.71999999999999997, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.390000000000001, 35.399999999999999, 944.0, 0, "IGC Enero", 104, "Árbol", 6482, 173.59999999999999, 1, "Picual" },
                    { -5023, 1.5, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.809999999999999, 37.890000000000001, 336.0, 0, "IGC Suelo", 104, "Suelo", 6429, 73.280000000000001, 1, "Picual" },
                    { -5022, 0.73999999999999999, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.469999999999999, 37.850000000000001, 1060.0, 0, "IGC Enero", 104, "Árbol", 6405, 206.38, 1, "Picual" },
                    { -5021, 0.70999999999999996, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.399999999999999, 37.25, 642.0, 0, "IGC Enero", 104, "Árbol", 6252, 124.55, 1, "Picual" },
                    { -5020, 1.8600000000000001, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.149999999999999, 40.460000000000001, 447.0, 0, "IGC Suelo", 104, "Suelo", 5794, 99.010000000000005, 1, "Picual" },
                    { -5019, 0.67000000000000004, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.370000000000001, 40.460000000000001, 952.0, 0, "IGC Enero", 104, "Árbol", 5635, 193.91999999999999, 1, "Picual" },
                    { -5018, 0.38, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.489999999999998, 40.25, 553.0, 0, "IGC Diciembre", 104, "Árbol", 5318, 118.84, 1, "Picual" },
                    { -5017, 0.23000000000000001, new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.899999999999999, 39.450000000000003, 1221.0, 0, "IGC Diciembre", 104, "Árbol", 5125, 255.19, 1, "Picual" },
                    { -5016, 0.34000000000000002, new DateTime(2024, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.420000000000002, 39.969999999999999, 1091.0, 0, "IGC Diciembre", 104, "Árbol", 5020, 222.78, 1, "Picual" },
                    { -5015, 0.32000000000000001, new DateTime(2024, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.27, 39.299999999999997, 825.0, 0, "IGC Diciembre", 104, "Árbol", 4878, 158.97999999999999, 1, "Picual" },
                    { -5014, 0.26000000000000001, new DateTime(2024, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.280000000000001, 39.380000000000003, 876.0, 0, "IGC Diciembre", 104, "Árbol", 4629, 168.88999999999999, 1, "Picual" },
                    { -5013, 0.45000000000000001, new DateTime(2024, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.82, 40.549999999999997, 1076.0, 0, "IGC Diciembre", 104, "Árbol", 4305, 213.25999999999999, 1, "Picual" },
                    { -5012, 0.27000000000000002, new DateTime(2024, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.170000000000002, 40.329999999999998, 752.0, 0, "IGC Diciembre", 104, "Árbol", 4103, 144.16, 1, "Picual" },
                    { -5011, 0.16, new DateTime(2024, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.960000000000001, 39.399999999999999, 1228.0, 0, "IGC Diciembre", 104, "Árbol", 3621, 220.55000000000001, 1, "Picual" },
                    { -5010, 0.11, new DateTime(2024, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.969999999999999, 42.710000000000001, 1015.0, 0, "IGC Diciembre", 104, "Árbol", 3540, 202.69999999999999, 1, "Picual" },
                    { -5009, 0.23000000000000001, new DateTime(2024, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.710000000000001, 38.960000000000001, 1016.0, 0, "IGC Octubre", 104, "Árbol", 2990, 179.93000000000001, 1, "Picual" },
                    { -5008, 0.13, new DateTime(2024, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.489999999999998, 41.630000000000003, 1048.0, 0, "IGC Octubre", 104, "Árbol", 2843, 183.30000000000001, 1, "Picual" },
                    { -5007, 0.33000000000000002, new DateTime(2024, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.16, 41.68, 1094.0, 0, "IGC Octubre", 104, "Árbol", 2775, 198.66999999999999, 1, "Picual" },
                    { -5006, 0.33000000000000002, new DateTime(2024, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.260000000000002, 40.259999999999998, 1112.0, 0, "IGC Octubre", 104, "Árbol", 2615, 191.93000000000001, 1, "Picual" },
                    { -5005, 0.14000000000000001, new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.779999999999999, 38.280000000000001, 812.0, 0, "IGC Octubre", 104, "Árbol", 2050, 128.13, 1, "Picual" },
                    { -5004, 0.29999999999999999, new DateTime(2024, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.550000000000001, 39.68, 764.0, 0, "IGC Octubre", 104, "Árbol", 1991, 126.44, 1, "Picual" },
                    { -5003, 0.19, new DateTime(2024, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13.66, 35.990000000000002, 851.0, 0, "IGC Octubre", 104, "Árbol", 1607, 116.25, 1, "Picual" },
                    { -5002, 0.17000000000000001, new DateTime(2024, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14.369999999999999, 36.75, 1066.0, 0, "IGC Octubre", 104, "Árbol", 1445, 153.18000000000001, 1, "Picual" },
                    { -5001, 0.070000000000000007, new DateTime(2024, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.5, 38.710000000000001, 917.0, 0, "IGC Octubre", 104, "Árbol", 1383, 142.13999999999999, 1, "Picual" },
                    { -4008, 2.9199999999999999, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.940000000000001, 43.0, 168.0, 0, "IGC Suelo", 103, "Suelo", 2999, 33.5, 1, "Picual" },
                    { -4007, 0.22, new DateTime(2023, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.620000000000001, 36.899999999999999, 524.0, 0, "IGC Diciembre", 103, "Árbol", 2451, 92.329999999999998, 1, "Picual" },
                    { -4006, 0.23999999999999999, new DateTime(2023, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.920000000000002, 39.060000000000002, 720.0, 0, "IGC Diciembre", 103, "Árbol", 1950, 121.81999999999999, 1, "Picual" },
                    { -4005, 0.20000000000000001, new DateTime(2023, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.81, 38.789999999999999, 446.0, 0, "IGC Diciembre", 103, "Árbol", 1501, 70.510000000000005, 1, "Picual" },
                    { -4004, 0.41999999999999998, new DateTime(2023, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.129999999999999, 38.68, 336.0, 0, "IGC Diciembre", 103, "Árbol", 1375, 60.920000000000002, 1, "Picual" },
                    { -4003, 0.25, new DateTime(2023, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.379999999999999, 36.560000000000002, 831.0, 0, "IGC Noviembre", 103, "Árbol", 1054, 144.43000000000001, 1, "Picual" },
                    { -4002, 0.11, new DateTime(2023, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.94, 37.359999999999999, 663.0, 0, "IGC Noviembre", 103, "Árbol", 666, 105.68000000000001, 1, "Picual" },
                    { -4001, 0.17999999999999999, new DateTime(2023, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14.51, 36.759999999999998, 342.0, 0, "IGC Noviembre", 103, "Árbol", 362, 49.619999999999997, 1, "Picual" },
                    { -3016, 0.48999999999999999, new DateTime(2023, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.760000000000002, 41.560000000000002, 729.0, 0, "IGC Suelo", 102, "Suelo", 4137, 158.63, 1, "Picual" },
                    { -3015, 0.70999999999999996, new DateTime(2023, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.620000000000001, 39.670000000000002, 896.0, 0, "IGC Suelo", 102, "Suelo", 3881, 175.80000000000001, 1, "Picual" },
                    { -3014, 0.44, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.32, 40.5, 347.0, 0, "IGC Diciembre", 102, "Árbol", 3480, 67.040000000000006, 1, "Picual" },
                    { -3013, 2.21, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.16, 44.119999999999997, 683.0, 0, "IGC Suelo", 102, "Suelo", 3439, 151.34999999999999, 1, "Picual" },
                    { -3012, 0.28000000000000003, new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.629999999999999, 45.32, 1007.0, 0, "IGC Diciembre", 102, "Árbol", 3103, 217.81, 1, "Picual" },
                    { -3011, 0.27000000000000002, new DateTime(2023, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.809999999999999, 44.469999999999999, 899.0, 0, "IGC Diciembre", 102, "Árbol", 3045, 187.08000000000001, 1, "Picual" },
                    { -3010, 0.26000000000000001, new DateTime(2023, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.07, 43.259999999999998, 1077.0, 0, "IGC Diciembre", 102, "Árbol", 2617, 216.15000000000001, 1, "Picual" },
                    { -3009, 0.26000000000000001, new DateTime(2023, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.48, 44.289999999999999, 1095.0, 0, "IGC Diciembre", 102, "Árbol", 2513, 224.25999999999999, 1, "Picual" },
                    { -3008, 0.28000000000000003, new DateTime(2023, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.120000000000001, 43.270000000000003, 620.0, 0, "IGC Diciembre", 102, "Árbol", 2288, 124.73999999999999, 1, "Picual" },
                    { -3007, 0.28000000000000003, new DateTime(2022, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.309999999999999, 44.740000000000002, 532.0, 0, "IGC Diciembre", 102, "Árbol", 2271, 108.05, 1, "Picual" },
                    { -3006, 0.27000000000000002, new DateTime(2022, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.690000000000001, 45.170000000000002, 808.0, 0, "IGC Diciembre", 102, "Árbol", 1819, 159.09999999999999, 1, "Picual" },
                    { -3005, 0.28999999999999998, new DateTime(2022, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.16, 46.380000000000003, 338.0, 0, "IGC Diciembre", 102, "Árbol", 1173, 64.760000000000005, 1, "Picual" },
                    { -3004, 0.34999999999999998, new DateTime(2022, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.649999999999999, 43.520000000000003, 628.0, 0, "IGC Diciembre", 102, "Árbol", 1122, 117.12, 1, "Picual" },
                    { -3003, 0.27000000000000002, new DateTime(2022, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.170000000000002, 42.890000000000001, 512.0, 0, "IGC Diciembre", 102, "Árbol", 1074, 98.150000000000006, 1, "Picual" },
                    { -3002, 0.27000000000000002, new DateTime(2022, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.059999999999999, 44.189999999999998, 400.0, 0, "IGC Diciembre", 102, "Árbol", 1055, 80.239999999999995, 1, "Picual" },
                    { -3001, 0.28999999999999998, new DateTime(2022, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.670000000000002, 43.079999999999998, 746.0, 0, "IGC Diciembre", 102, "Árbol", 939, 146.74000000000001, 1, "Picual" },
                    { -2013, 0.25, new DateTime(2022, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24.710000000000001, 44.399999999999999, 601.0, 0, "Aceituna (2)", 101, "Árbol", 5574, 148.50999999999999, 1, "Picual" },
                    { -2012, 0.26000000000000001, new DateTime(2022, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21.98, 41.909999999999997, 745.0, 0, "Hojiblanca", 101, "Árbol", 5328, 163.75, 1, "Hojiblanca" },
                    { -2011, 0.26000000000000001, new DateTime(2022, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.149999999999999, 38.920000000000002, 661.0, 0, "Aceituna (1)", 101, "Árbol", 4884, 133.19, 1, "Picual" },
                    { -2010, 0.26000000000000001, new DateTime(2021, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.75, 36.549999999999997, 709.0, 0, "Hojiblanca", 101, "Árbol", 4719, 125.84999999999999, 1, "Hojiblanca" },
                    { -2009, 0.27000000000000002, new DateTime(2021, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.969999999999999, 39.57, 485.0, 0, "Hojiblanca", 101, "Árbol", 4265, 96.859999999999999, 1, "Hojiblanca" },
                    { -2008, 0.27000000000000002, new DateTime(2021, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.969999999999999, 39.57, 228.0, 0, "Aceituna (1)", 101, "Árbol", 4265, 45.530000000000001, 1, "Picual" },
                    { -2007, 0.22, new DateTime(2021, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23.199999999999999, 43.329999999999998, 929.0, 0, "Aceituna (1)", 101, "Árbol", 4016, 215.53, 1, "Picual" },
                    { -2006, 0.25, new DateTime(2021, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23.16, 41.159999999999997, 835.0, 0, "Aceituna (1)", 101, "Árbol", 3936, 193.38999999999999, 1, "Picual" },
                    { -2005, 0.14999999999999999, new DateTime(2021, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23.670000000000002, 45.0, 676.0, 0, "Aceituna (1)", 101, "Árbol", 3190, 160.00999999999999, 1, "Picual" },
                    { -2004, 0.13, new DateTime(2021, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.48, 42.390000000000001, 821.0, 0, "Aceituna (1)", 101, "Árbol", 3113, 184.56, 1, "Picual" },
                    { -2003, 0.11, new DateTime(2021, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.52, 43.740000000000002, 563.0, 0, "Aceituna (1)", 101, "Árbol", 2751, 126.79000000000001, 1, "Picual" },
                    { -2002, 0.16, new DateTime(2021, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24.859999999999999, 48.609999999999999, 636.0, 0, "Aceituna (1)", 101, "Árbol", 2717, 158.11000000000001, 1, "Picual" },
                    { -2001, 0.19, new DateTime(2021, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.129999999999999, 45.560000000000002, 690.0, 0, "Aceituna (1)", 101, "Árbol", 2371, 152.69999999999999, 1, "Picual" },
                    { -1026, 1.24, new DateTime(2021, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.399999999999999, 40.07, 508.0, 0, "Aceituna (2)", 100, "Árbol", 9656, 113.79000000000001, 1, "Picual" },
                    { -1025, 0.28000000000000003, new DateTime(2021, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.890000000000001, 36.75, 947.0, 0, "Aceituna (1)", 100, "Árbol", 9550, 178.88999999999999, 1, "Picual" },
                    { -1024, 0.91000000000000003, new DateTime(2021, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.68, 36.43, 459.0, 0, "Aceituna (2)", 100, "Árbol", 9437, 94.920000000000002, 1, "Picual" },
                    { -1023, 0.23000000000000001, new DateTime(2021, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.609999999999999, 38.259999999999998, 1171.0, 0, "Aceituna (1)", 100, "Árbol", 8686, 241.34, 1, "Picual" },
                    { -1022, 1.22, new DateTime(2021, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.5, 36.359999999999999, 220.0, 0, "Aceituna (2)", 100, "Árbol", 8623, 45.100000000000001, 1, "Picual" },
                    { -1021, 0.17000000000000001, new DateTime(2021, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.550000000000001, 37.560000000000002, 1139.0, 0, "Aceituna (2)", 100, "Árbol", 8580, 234.06999999999999, 1, "Picual" },
                    { -1020, 0.22, new DateTime(2021, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.77, 36.5, 806.0, 0, "Aceituna (2)", 100, "Árbol", 7978, 159.34999999999999, 1, "Picual" },
                    { -1019, 0.20999999999999999, new DateTime(2021, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.030000000000001, 40.090000000000003, 1113.0, 0, "Aceituna (1)", 100, "Árbol", 7389, 245.19, 1, "Picual" },
                    { -1018, 0.22, new DateTime(2021, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23.010000000000002, 41.840000000000003, 927.0, 0, "Aceituna (1)", 100, "Árbol", 7201, 213.30000000000001, 1, "Picual" },
                    { -1017, 0.23000000000000001, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.440000000000001, 37.619999999999997, 789.0, 0, "Aceituna (1)", 100, "Árbol", 6198, 153.38, 1, "Picual" },
                    { -1016, 0.45000000000000001, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22.199999999999999, 43.119999999999997, 758.0, 0, "Aceituna (1)", 100, "Árbol", 6134, 168.28, 1, "Picual" },
                    { -1015, 0.26000000000000001, new DateTime(2021, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.559999999999999, 39.049999999999997, 1234.0, 0, "Aceituna (1)", 100, "Árbol", 6072, 253.71000000000001, 1, "Picual" },
                    { -1014, 0.26000000000000001, new DateTime(2021, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.699999999999999, 38.659999999999997, 1054.0, 0, "Aceituna (1)", 100, "Árbol", 5682, 218.18000000000001, 1, "Picual" },
                    { -1013, 0.23999999999999999, new DateTime(2020, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.02, 38.590000000000003, 891.0, 0, "Aceituna (1)", 100, "Árbol", 5394, 178.38, 1, "Picual" },
                    { -1012, 0.25, new DateTime(2020, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20.379999999999999, 39.270000000000003, 885.0, 0, "Aceituna (1)", 100, "Árbol", 4837, 180.36000000000001, 1, "Picual" },
                    { -1011, 0.29999999999999999, new DateTime(2020, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.75, 40.200000000000003, 1002.0, 0, "Aceituna (1)", 100, "Árbol", 4648, 197.90000000000001, 1, "Picual" },
                    { -1010, 0.26000000000000001, new DateTime(2020, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.379999999999999, 40.420000000000002, 916.0, 0, "Aceituna (1)", 100, "Árbol", 4458, 177.52000000000001, 1, "Picual" },
                    { -1009, 0.34999999999999998, new DateTime(2020, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18.809999999999999, 39.280000000000001, 797.0, 0, "Aceituna (1)", 100, "Árbol", 4451, 149.91999999999999, 1, "Picual" },
                    { -1008, 0.28999999999999998, new DateTime(2020, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19.09, 42.869999999999997, 761.0, 0, "Aceituna (1)", 100, "Árbol", 3733, 145.28, 1, "Picual" },
                    { -1007, 0.5, new DateTime(2020, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.329999999999998, 36.93, 917.0, 0, "Aceituna (1)", 100, "Árbol", 3700, 149.75, 1, "Picual" },
                    { -1006, 0.23000000000000001, new DateTime(2020, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.870000000000001, 35.229999999999997, 1152.0, 0, "Aceituna (1)", 100, "Árbol", 2899, 205.86000000000001, 1, "Picual" },
                    { -1005, 0.20000000000000001, new DateTime(2020, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.699999999999999, 35.460000000000001, 1042.0, 0, "Aceituna (1)", 100, "Árbol", 2740, 174.00999999999999, 1, "Picual" },
                    { -1004, 0.34000000000000002, new DateTime(2020, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17.109999999999999, 36.130000000000003, 958.0, 0, "Aceituna (1)", 100, "Árbol", 2478, 163.91, 1, "Picual" },
                    { -1003, 0.29999999999999999, new DateTime(2020, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.530000000000001, 36.75, 893.0, 0, "Aceituna (1)", 100, "Árbol", 2356, 147.61000000000001, 1, "Picual" },
                    { -1002, 0.19, new DateTime(2020, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16.84, 31.760000000000002, 939.0, 0, "Aceituna (1)", 100, "Árbol", 1438, 158.13, 1, "Picual" },
                    { -1001, 0.23000000000000001, new DateTime(2020, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15.74, 32.579999999999998, 938.0, 0, "Aceituna (1)", 100, "Árbol", 1378, 147.63999999999999, 1, "Picual" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5027);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5026);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5025);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5024);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5023);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5022);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5021);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5020);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5019);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5018);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5017);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5016);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5015);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5014);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5013);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5012);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5011);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5010);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -5001);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -4001);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3016);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3015);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3014);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3013);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3012);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3011);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3010);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -3001);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2013);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2012);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2011);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2010);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -2001);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1026);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1025);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1024);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1023);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1022);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1021);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1020);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1019);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1018);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1017);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1016);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1015);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1014);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1013);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1012);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1011);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1010);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1009);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1008);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1007);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1006);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1005);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1004);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1003);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1002);

            migrationBuilder.DeleteData(
                table: "OliveTicket",
                keyColumn: "Id",
                keyValue: -1001);
        }
    }
}
