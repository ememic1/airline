using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddEverythingBackToFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AirlineId",
                table: "Aircrafts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Airlines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IATA = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ICAO = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Airlines", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 1,
                column: "AirlineId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 2,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 3,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 4,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 5,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 6,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 7,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 8,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 9,
                column: "AirlineId",
                value: 26);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 10,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 11,
                column: "AirlineId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 12,
                column: "AirlineId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 13,
                column: "AirlineId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 14,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 15,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 16,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 17,
                column: "AirlineId",
                value: 22);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 18,
                column: "AirlineId",
                value: 23);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 19,
                column: "AirlineId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 20,
                column: "AirlineId",
                value: 28);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 21,
                column: "AirlineId",
                value: 32);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 22,
                column: "AirlineId",
                value: 28);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 23,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 24,
                column: "AirlineId",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 25,
                column: "AirlineId",
                value: 26);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 26,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 27,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 28,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 29,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 30,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 31,
                column: "AirlineId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 32,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 33,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 34,
                column: "AirlineId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 35,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 36,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 37,
                column: "AirlineId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 38,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 39,
                column: "AirlineId",
                value: 31);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 40,
                column: "AirlineId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 41,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 42,
                column: "AirlineId",
                value: 22);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 43,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 44,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 45,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 46,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 47,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 48,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 49,
                column: "AirlineId",
                value: 35);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 50,
                column: "AirlineId",
                value: 22);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 51,
                column: "AirlineId",
                value: 23);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 52,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 53,
                column: "AirlineId",
                value: 26);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 54,
                column: "AirlineId",
                value: 43);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 55,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 56,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 57,
                column: "AirlineId",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 58,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 59,
                column: "AirlineId",
                value: 33);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 60,
                column: "AirlineId",
                value: 33);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 61,
                column: "AirlineId",
                value: 38);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 62,
                column: "AirlineId",
                value: 42);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 63,
                column: "AirlineId",
                value: 33);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 64,
                column: "AirlineId",
                value: 38);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 65,
                column: "AirlineId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 66,
                column: "AirlineId",
                value: 23);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 67,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 68,
                column: "AirlineId",
                value: 34);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 69,
                column: "AirlineId",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 70,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 71,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 72,
                column: "AirlineId",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 73,
                column: "AirlineId",
                value: 26);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 74,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 75,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 76,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 77,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 78,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 79,
                column: "AirlineId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 80,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 81,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 82,
                column: "AirlineId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 83,
                column: "AirlineId",
                value: 27);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 84,
                column: "AirlineId",
                value: 38);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 85,
                column: "AirlineId",
                value: 39);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 86,
                column: "AirlineId",
                value: 39);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 87,
                column: "AirlineId",
                value: 28);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 88,
                column: "AirlineId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 89,
                column: "AirlineId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 90,
                column: "AirlineId",
                value: 39);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 91,
                column: "AirlineId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 92,
                column: "AirlineId",
                value: 41);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 93,
                column: "AirlineId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 94,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 95,
                column: "AirlineId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 96,
                column: "AirlineId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 97,
                column: "AirlineId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 98,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 99,
                column: "AirlineId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 100,
                column: "AirlineId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 101,
                column: "AirlineId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 102,
                column: "AirlineId",
                value: 36);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 103,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 104,
                column: "AirlineId",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 105,
                column: "AirlineId",
                value: 31);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 106,
                column: "AirlineId",
                value: 35);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 107,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 108,
                column: "AirlineId",
                value: 32);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 109,
                column: "AirlineId",
                value: 32);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 110,
                column: "AirlineId",
                value: 32);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 111,
                column: "AirlineId",
                value: 25);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 112,
                column: "AirlineId",
                value: 25);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 113,
                column: "AirlineId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 114,
                column: "AirlineId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 115,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 116,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 117,
                column: "AirlineId",
                value: 39);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 118,
                column: "AirlineId",
                value: 27);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 119,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 120,
                column: "AirlineId",
                value: 27);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 121,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 122,
                column: "AirlineId",
                value: 29);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 123,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 124,
                column: "AirlineId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 125,
                column: "AirlineId",
                value: 40);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 126,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 127,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 128,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 129,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 130,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 131,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 132,
                column: "AirlineId",
                value: 41);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 133,
                column: "AirlineId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 134,
                column: "AirlineId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 135,
                column: "AirlineId",
                value: 24);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 136,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 137,
                column: "AirlineId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 138,
                column: "AirlineId",
                value: 36);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 139,
                column: "AirlineId",
                value: 26);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 140,
                column: "AirlineId",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 141,
                column: "AirlineId",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 142,
                column: "AirlineId",
                value: 39);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 143,
                column: "AirlineId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 144,
                column: "AirlineId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 145,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 146,
                column: "AirlineId",
                value: 23);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 147,
                column: "AirlineId",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 148,
                column: "AirlineId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 149,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 150,
                column: "AirlineId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 151,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 152,
                column: "AirlineId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 153,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 154,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 155,
                column: "AirlineId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 156,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 157,
                column: "AirlineId",
                value: 37);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 158,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 159,
                column: "AirlineId",
                value: 22);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 160,
                column: "AirlineId",
                value: 40);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 161,
                column: "AirlineId",
                value: 40);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 162,
                column: "AirlineId",
                value: 27);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 163,
                column: "AirlineId",
                value: 43);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 164,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 165,
                column: "AirlineId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 166,
                column: "AirlineId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 167,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 168,
                column: "AirlineId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 169,
                column: "AirlineId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 170,
                column: "AirlineId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 171,
                column: "AirlineId",
                value: 33);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 172,
                column: "AirlineId",
                value: 33);

            migrationBuilder.UpdateData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 173,
                column: "AirlineId",
                value: 33);

            migrationBuilder.InsertData(
                table: "Airlines",
                columns: new[] { "Id", "IATA", "ICAO", "Name" },
                values: new object[,]
                {
                    { 1, "JU", "ASL", "Air Serbia" },
                    { 2, "OU", "CTN", "Croatia Airlines" },
                    { 3, "ZB", "ABN", "Air Albania" },
                    { 4, "FB", "LZB", "Bulgaria Air" },
                    { 5, "RO", "ROT", "TAROM" },
                    { 6, "A3", "AEE", "Aegean Airlines" },
                    { 7, "ZQ", "MNE", "Air Montenegro" },
                    { 8, "IN", "MAK", "MAT Macedonian Airlines" },
                    { 9, "JA", "BON", "B&H Airlines" },
                    { 10, "E5", "RGB", "Air Arabia Egypt" },
                    { 11, "JP", "ADR", "Adria Airways" },
                    { 12, "TK", "THY", "Turkish Airlines" },
                    { 13, "AA", "AAL", "American Airlines" },
                    { 14, "DL", "DAL", "Delta Air Lines" },
                    { 15, "UA", "UAL", "United Airlines" },
                    { 16, "AF", "AFR", "Air France" },
                    { 17, "LH", "DLH", "Lufthansa" },
                    { 18, "BA", "BAW", "British Airways" },
                    { 19, "KL", "KLM", "KLM Royal Dutch Airlines" },
                    { 20, "EK", "UAE", "Emirates" },
                    { 21, "QR", "QTR", "Qatar Airways" },
                    { 22, "SQ", "SIA", "Singapore Airlines" },
                    { 23, "CX", "CPA", "Cathay Pacific" },
                    { 24, "QF", "QFA", "Qantas" },
                    { 25, "NZ", "ANZ", "Air New Zealand" },
                    { 26, "ET", "ETH", "Ethiopian Airlines" },
                    { 27, "JL", "JAL", "Japan Airlines" },
                    { 28, "CA", "CCA", "Air China" },
                    { 29, "AC", "ACA", "Air Canada" },
                    { 30, "FR", "RYR", "Ryanair" },
                    { 31, "U2", "EZY", "EasyJet" },
                    { 32, "LA", "LAN", "LATAM Airlines Group" },
                    { 33, "VI", "VDA", "Volga-Dnepr Airlines" },
                    { 34, "4Y", "BGA", "Airbus Transport International" },
                    { 35, "FX", "FDX", "FedEx Express" },
                    { 36, "5Y", "GTI", "Atlas Air" },
                    { 37, "LY", "LYN", "Lynden Air Cargo" },
                    { 38, "KB", "KBA", "Kenn Borek Air" },
                    { 39, "LM", "LOG", "Loganair" },
                    { 40, "7Z", "PHS", "PHI Aviation" },
                    { 41, "NJ", "EJA", "NetJets" },
                    { 42, "NP", "NIA", "Nile Air" },
                    { 43, "SA", "SAA", "South African Airways" }
                });

            migrationBuilder.InsertData(
                table: "Aircrafts",
                columns: new[] { "Id", "AirlineId", "Description", "Model", "RegistrationNumber" },
                values: new object[,]
                {
                    { 174, 31, "Airbus A320-200 Neo", "A20N", "GUZHA" },
                    { 175, 6, "Airbus A320-200 Neo", "A20N", "SXNEO" },
                    { 176, 17, "Airbus A320-100/200 Ceo", "A320", "DAIUQ" },
                    { 177, 1, "Airbus A320-100/200 Ceo", "A320", "YUAPO" },
                    { 178, 13, "Airbus A319 Ceo", "A319", "N742PS" },
                    { 179, 15, "Airbus A319 Ceo", "A319", "N839UA" },
                    { 180, 12, "Airbus A321-200 Neo", "A21N", "TCLSN" },
                    { 181, 14, "Airbus A321-100/200 Ceo", "A321", "N301DN" },
                    { 182, 18, "Airbus A320-100/200 Ceo", "A320", "GEUYP" },
                    { 183, 29, "Airbus A319 Ceo", "A319", "CFYIY" },
                    { 184, 30, "Boeing 737-800 pax", "B738", "EIDHW" },
                    { 185, 13, "Boeing 737-800 pax", "B738", "N917NN" },
                    { 186, 15, "Boeing 737-800 pax", "B738", "N76518" },
                    { 187, 19, "Boeing 737 MAX 8 pax", "B38M", "PHBCA" },
                    { 188, 12, "Boeing 737 MAX 8 pax", "B38M", "TCLCO" },
                    { 189, 14, "Boeing 737-700 pax", "B737", "N303DQ" },
                    { 190, 15, "Boeing 737-900 pax", "B739", "N62895" },
                    { 191, 29, "Boeing 737 MAX 9 pax", "B39M", "CFSMS" },
                    { 192, 24, "Boeing 737-800 pax", "B738", "VHVXM" },
                    { 193, 26, "Boeing 737 MAX 8 pax", "B38M", "ETAVM" },
                    { 194, 30, "Boeing 737-800 pax", "B738", "EIEBE" },
                    { 195, 30, "Boeing 737-800 pax", "B738", "EIFRO" },
                    { 196, 30, "Boeing 737 MAX 8 200", "B38M", "EIHAT" },
                    { 197, 31, "Airbus A319 Ceo", "A319", "GEZGA" },
                    { 198, 31, "Airbus A320-100/200 Ceo", "A320", "GEZUA" },
                    { 199, 31, "Airbus A321-200 Neo", "A21N", "GUZMA" },
                    { 200, 13, "Airbus A320-100/200 Ceo", "A320", "N106US" },
                    { 201, 13, "Airbus A321-100/200 Ceo", "A321", "N162AA" },
                    { 202, 13, "Airbus A321-200 Neo", "A21N", "N400AN" },
                    { 203, 14, "Airbus A320-100/200 Ceo", "A320", "N373NW" },
                    { 204, 14, "Airbus A320-200 Neo", "A20N", "N501DZ" },
                    { 205, 14, "Boeing 737-800 pax", "B738", "N3746H" },
                    { 206, 15, "Boeing 737-700 pax", "B737", "N14735" },
                    { 207, 15, "Airbus A320-100/200 Ceo", "A320", "N475UA" },
                    { 208, 15, "Boeing 737 MAX 8 pax", "B38M", "N27503" },
                    { 209, 12, "Boeing 737-800 pax", "B738", "TCJHL" },
                    { 210, 12, "Airbus A320-100/200 Ceo", "A320", "TCJPR" },
                    { 211, 12, "Airbus A321-100/200 Ceo", "A321", "TCJSL" },
                    { 212, 17, "Airbus A319 Ceo", "A319", "DAILU" },
                    { 213, 17, "Airbus A320-200 Neo", "A20N", "DAINC" },
                    { 214, 17, "Airbus A321-200 Neo", "A21N", "DAIED" },
                    { 215, 16, "Airbus A319 Ceo", "A319", "FGRXG" },
                    { 216, 16, "Airbus A320-100/200 Ceo", "A320", "FGKXP" },
                    { 217, 16, "Airbus A321-100/200 Ceo", "A321", "FGTAT" },
                    { 218, 18, "Airbus A319 Ceo", "A319", "GEUPJ" },
                    { 219, 18, "Airbus A320-200 Neo", "A20N", "GTTNA" },
                    { 220, 18, "Airbus A321-200 Neo", "A21N", "GNEOR" },
                    { 221, 19, "Boeing 737-700 pax", "B737", "PHBGT" },
                    { 222, 19, "Boeing 737-800 pax", "B738", "PHBXY" },
                    { 223, 19, "Boeing 737-900 pax", "B739", "PHBXS" },
                    { 224, 6, "Airbus A320-100/200 Ceo", "A320", "SXDGY" },
                    { 225, 6, "Airbus A321-100/200 Ceo", "A321", "SXDVZ" },
                    { 226, 28, "Boeing 737-800 pax", "B738", "B5497" },
                    { 227, 28, "Airbus A319 Ceo", "A319", "B6185" },
                    { 228, 28, "Airbus A321-100/200 Ceo", "A321", "B1880" },
                    { 229, 29, "Boeing 737 MAX 8 pax", "B738", "CFSNQ" },
                    { 230, 29, "Airbus A321-100/200 Ceo", "A321", "CGITU" },
                    { 231, 10, "Airbus A320-100/200 Ceo", "A320", "SUNMA" },
                    { 232, 42, "Airbus A320-100/200 Ceo", "A320", "SUNPD" },
                    { 233, 43, "Airbus A319 Ceo", "A319", "ZSSFJ" },
                    { 234, 20, "Airbus A380 pax", "A388", "A6-EOM" },
                    { 235, 20, "Airbus A380 pax", "A388", "A6-EVS" },
                    { 236, 20, "Boeing 777-300ER pax", "B77W", "A6-EQH" },
                    { 237, 20, "Boeing 777-300ER pax", "B77W", "A6-ENV" },
                    { 238, 20, "Boeing 777-200LR pax", "B772", "A6-EWI" },
                    { 239, 21, "Airbus A350-1000", "A35K", "A7-ANB" },
                    { 240, 21, "Airbus A350-900", "A359", "A7-ALZ" },
                    { 241, 21, "Boeing 777-300ER pax", "B77W", "A7-BEV" },
                    { 242, 21, "Boeing 787-9 pax", "B789", "A7-BHN" },
                    { 243, 21, "Boeing 747-8F", "B748", "A7-BGB" }
                });

            migrationBuilder.InsertData(
                table: "SeatingConfigs",
                columns: new[] { "Id", "AircraftId", "RowCount", "SeatClass", "SeatsPerRow" },
                values: new object[,]
                {
                    { 520, 174, 31, 0, 6 },
                    { 521, 174, 0, 1, 0 },
                    { 522, 174, 0, 2, 0 },
                    { 523, 175, 28, 0, 6 },
                    { 524, 175, 3, 1, 4 },
                    { 525, 175, 0, 2, 0 },
                    { 526, 176, 26, 0, 6 },
                    { 527, 176, 4, 1, 4 },
                    { 528, 176, 0, 2, 0 },
                    { 529, 177, 24, 0, 6 },
                    { 530, 177, 2, 1, 4 },
                    { 531, 177, 0, 2, 0 },
                    { 532, 178, 20, 0, 6 },
                    { 533, 178, 0, 1, 0 },
                    { 534, 178, 2, 2, 4 },
                    { 535, 179, 20, 0, 6 },
                    { 536, 179, 0, 1, 0 },
                    { 537, 179, 2, 2, 4 },
                    { 538, 180, 27, 0, 6 },
                    { 539, 180, 5, 1, 4 },
                    { 540, 180, 0, 2, 0 },
                    { 541, 181, 28, 0, 6 },
                    { 542, 181, 0, 1, 0 },
                    { 543, 181, 5, 2, 4 },
                    { 544, 182, 27, 0, 6 },
                    { 545, 182, 4, 1, 4 },
                    { 546, 182, 0, 2, 0 },
                    { 547, 183, 18, 0, 6 },
                    { 548, 183, 4, 1, 4 },
                    { 549, 183, 0, 2, 0 },
                    { 550, 184, 31, 0, 6 },
                    { 551, 184, 0, 1, 0 },
                    { 552, 184, 0, 2, 0 },
                    { 553, 185, 26, 0, 6 },
                    { 554, 185, 0, 1, 0 },
                    { 555, 185, 4, 2, 4 },
                    { 556, 186, 25, 0, 6 },
                    { 557, 186, 0, 1, 0 },
                    { 558, 186, 4, 2, 4 },
                    { 559, 187, 31, 0, 6 },
                    { 560, 187, 0, 1, 0 },
                    { 561, 187, 0, 2, 0 },
                    { 562, 188, 23, 0, 6 },
                    { 563, 188, 4, 1, 4 },
                    { 564, 188, 0, 2, 0 },
                    { 565, 189, 19, 0, 6 },
                    { 566, 189, 0, 1, 0 },
                    { 567, 189, 3, 2, 4 },
                    { 568, 190, 27, 0, 6 },
                    { 569, 190, 0, 1, 0 },
                    { 570, 190, 5, 2, 4 },
                    { 571, 191, 26, 0, 6 },
                    { 572, 191, 4, 1, 4 },
                    { 573, 191, 0, 2, 0 },
                    { 574, 192, 27, 0, 6 },
                    { 575, 192, 3, 1, 4 },
                    { 576, 192, 0, 2, 0 },
                    { 577, 193, 24, 0, 6 },
                    { 578, 193, 4, 1, 4 },
                    { 579, 193, 0, 2, 0 },
                    { 580, 194, 31, 0, 6 },
                    { 581, 194, 0, 1, 0 },
                    { 582, 194, 0, 2, 0 },
                    { 583, 195, 31, 0, 6 },
                    { 584, 195, 0, 1, 0 },
                    { 585, 195, 0, 2, 0 },
                    { 586, 196, 33, 0, 6 },
                    { 587, 196, 0, 1, 0 },
                    { 588, 196, 0, 2, 0 },
                    { 589, 197, 26, 0, 6 },
                    { 590, 197, 0, 1, 0 },
                    { 591, 197, 0, 2, 0 },
                    { 592, 198, 31, 0, 6 },
                    { 593, 198, 0, 1, 0 },
                    { 594, 198, 0, 2, 0 },
                    { 595, 199, 39, 0, 6 },
                    { 596, 199, 0, 1, 0 },
                    { 597, 199, 0, 2, 0 },
                    { 598, 200, 23, 0, 6 },
                    { 599, 200, 0, 1, 0 },
                    { 600, 200, 3, 2, 4 },
                    { 601, 201, 28, 0, 6 },
                    { 602, 201, 0, 1, 0 },
                    { 603, 201, 4, 2, 4 },
                    { 604, 202, 30, 0, 6 },
                    { 605, 202, 0, 1, 0 },
                    { 606, 202, 5, 2, 4 },
                    { 607, 203, 24, 0, 6 },
                    { 608, 203, 0, 1, 0 },
                    { 609, 203, 4, 2, 4 },
                    { 610, 204, 29, 0, 6 },
                    { 611, 204, 0, 1, 0 },
                    { 612, 204, 5, 2, 4 },
                    { 613, 205, 25, 0, 6 },
                    { 614, 205, 0, 1, 0 },
                    { 615, 205, 4, 2, 4 },
                    { 616, 206, 19, 0, 6 },
                    { 617, 206, 0, 1, 0 },
                    { 618, 206, 3, 2, 4 },
                    { 619, 207, 23, 0, 6 },
                    { 620, 207, 0, 1, 0 },
                    { 621, 207, 3, 2, 4 },
                    { 622, 208, 25, 0, 6 },
                    { 623, 208, 0, 1, 0 },
                    { 624, 208, 4, 2, 4 },
                    { 625, 209, 23, 0, 6 },
                    { 626, 209, 4, 1, 4 },
                    { 627, 209, 0, 2, 0 },
                    { 628, 210, 23, 0, 6 },
                    { 629, 210, 4, 1, 4 },
                    { 630, 210, 0, 2, 0 },
                    { 631, 211, 28, 0, 6 },
                    { 632, 211, 5, 1, 4 },
                    { 633, 211, 0, 2, 0 },
                    { 634, 212, 21, 0, 6 },
                    { 635, 212, 3, 1, 4 },
                    { 636, 212, 0, 2, 0 },
                    { 637, 213, 28, 0, 6 },
                    { 638, 213, 3, 1, 4 },
                    { 639, 213, 0, 2, 0 },
                    { 640, 214, 34, 0, 6 },
                    { 641, 214, 3, 1, 4 },
                    { 642, 214, 0, 2, 0 },
                    { 643, 215, 22, 0, 6 },
                    { 644, 215, 2, 1, 4 },
                    { 645, 215, 0, 2, 0 },
                    { 646, 216, 27, 0, 6 },
                    { 647, 216, 3, 1, 4 },
                    { 648, 216, 0, 2, 0 },
                    { 649, 217, 33, 0, 6 },
                    { 650, 217, 0, 1, 0 },
                    { 651, 217, 0, 2, 0 },
                    { 652, 218, 22, 0, 6 },
                    { 653, 218, 3, 1, 4 },
                    { 654, 218, 0, 2, 0 },
                    { 655, 219, 28, 0, 6 },
                    { 656, 219, 3, 1, 4 },
                    { 657, 219, 0, 2, 0 },
                    { 658, 220, 35, 0, 6 },
                    { 659, 220, 3, 1, 4 },
                    { 660, 220, 0, 2, 0 },
                    { 661, 221, 20, 0, 6 },
                    { 662, 221, 3, 1, 4 },
                    { 663, 221, 0, 2, 0 },
                    { 664, 222, 28, 0, 6 },
                    { 665, 222, 3, 1, 4 },
                    { 666, 222, 0, 2, 0 },
                    { 667, 223, 30, 0, 6 },
                    { 668, 223, 2, 1, 4 },
                    { 669, 223, 0, 2, 0 },
                    { 670, 224, 27, 0, 6 },
                    { 671, 224, 2, 1, 4 },
                    { 672, 224, 0, 2, 0 },
                    { 673, 225, 34, 0, 6 },
                    { 674, 225, 2, 1, 4 },
                    { 675, 225, 0, 2, 0 },
                    { 676, 226, 26, 0, 6 },
                    { 677, 226, 2, 1, 4 },
                    { 678, 226, 0, 2, 0 },
                    { 679, 227, 20, 0, 6 },
                    { 680, 227, 2, 1, 4 },
                    { 681, 227, 0, 2, 0 },
                    { 682, 228, 29, 0, 6 },
                    { 683, 228, 3, 1, 4 },
                    { 684, 228, 0, 2, 0 },
                    { 685, 229, 25, 0, 6 },
                    { 686, 229, 4, 1, 4 },
                    { 687, 229, 0, 2, 0 },
                    { 688, 230, 29, 0, 6 },
                    { 689, 230, 4, 1, 4 },
                    { 690, 230, 0, 2, 0 },
                    { 691, 231, 29, 0, 6 },
                    { 692, 231, 0, 1, 0 },
                    { 693, 231, 0, 2, 0 },
                    { 694, 232, 25, 0, 6 },
                    { 695, 232, 2, 1, 4 },
                    { 696, 232, 0, 2, 0 },
                    { 697, 233, 19, 0, 6 },
                    { 698, 233, 4, 1, 4 },
                    { 699, 233, 0, 2, 0 },
                    { 700, 234, 40, 0, 10 },
                    { 701, 234, 19, 1, 4 },
                    { 702, 234, 4, 2, 4 },
                    { 703, 235, 56, 0, 10 },
                    { 704, 235, 14, 1, 4 },
                    { 705, 235, 0, 2, 0 },
                    { 706, 236, 34, 0, 10 },
                    { 707, 236, 7, 1, 6 },
                    { 708, 236, 2, 2, 4 },
                    { 709, 237, 44, 0, 10 },
                    { 710, 237, 7, 1, 6 },
                    { 711, 237, 0, 2, 0 },
                    { 712, 238, 32, 0, 10 },
                    { 713, 238, 6, 1, 6 },
                    { 714, 238, 0, 2, 0 },
                    { 715, 239, 32, 0, 9 },
                    { 716, 239, 12, 1, 4 },
                    { 717, 239, 0, 2, 0 },
                    { 718, 240, 28, 0, 9 },
                    { 719, 240, 9, 1, 4 },
                    { 720, 240, 0, 2, 0 },
                    { 721, 241, 36, 0, 9 },
                    { 722, 241, 11, 1, 4 },
                    { 723, 241, 0, 2, 0 },
                    { 724, 242, 32, 0, 9 },
                    { 725, 242, 8, 1, 4 },
                    { 726, 242, 0, 2, 0 },
                    { 727, 243, 32, 0, 8 },
                    { 728, 243, 8, 1, 4 },
                    { 729, 243, 2, 2, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aircrafts_AirlineId",
                table: "Aircrafts",
                column: "AirlineId");

            migrationBuilder.AddForeignKey(
                name: "FK_Aircrafts_Airlines_AirlineId",
                table: "Aircrafts",
                column: "AirlineId",
                principalTable: "Airlines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Aircrafts_Airlines_AirlineId",
                table: "Aircrafts");

            migrationBuilder.DropTable(
                name: "Airlines");

            migrationBuilder.DropIndex(
                name: "IX_Aircrafts_AirlineId",
                table: "Aircrafts");

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 520);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 526);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 528);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 529);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 530);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 535);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 536);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 537);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 538);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 539);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 540);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 541);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 542);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 543);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 544);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 545);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 546);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 547);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 548);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 549);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 550);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 551);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 552);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 553);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 554);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 555);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 556);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 557);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 558);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 559);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 560);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 561);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 562);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 563);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 564);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 565);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 566);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 567);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 568);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 569);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 570);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 571);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 572);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 573);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 574);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 575);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 576);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 577);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 578);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 579);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 580);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 581);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 582);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 583);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 584);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 585);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 586);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 587);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 588);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 589);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 590);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 591);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 592);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 593);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 594);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 595);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 596);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 597);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 598);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 599);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 600);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 604);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 605);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 606);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 607);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 608);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 609);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 610);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 615);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 616);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 617);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 618);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 619);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 620);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 625);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 626);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 627);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 628);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 629);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 630);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 635);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 636);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 637);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 638);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 639);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 640);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 641);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 642);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 643);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 644);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 645);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 646);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 647);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 648);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 649);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 650);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 651);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 652);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 653);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 654);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 655);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 656);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 657);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 658);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 659);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 660);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 661);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 662);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 663);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 664);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 665);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 666);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 667);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 668);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 669);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 670);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 671);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 672);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 673);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 674);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 675);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 676);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 677);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 678);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 679);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 680);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 681);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 682);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 683);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 684);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 685);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 686);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 687);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 688);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 689);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 690);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 691);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 692);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 693);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 694);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 695);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 696);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 697);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 698);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 699);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 700);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 701);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 702);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 703);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 704);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 705);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 706);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 707);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 708);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 709);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 710);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 711);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 712);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 713);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 714);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 715);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 716);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 717);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 718);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 719);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 720);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 721);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 722);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 723);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 724);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 725);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 726);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 727);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 728);

            migrationBuilder.DeleteData(
                table: "SeatingConfigs",
                keyColumn: "Id",
                keyValue: 729);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Aircrafts",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DropColumn(
                name: "AirlineId",
                table: "Aircrafts");
        }
    }
}
