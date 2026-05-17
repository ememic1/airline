using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddedFaresModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusinessPrice",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "EconomyPrice",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "FirstClassPrice",
                table: "Flights");

            migrationBuilder.AddColumn<int>(
                name: "FaresId",
                table: "Flights",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Fares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EconomyPrice = table.Column<float>(type: "float", nullable: false),
                    BusinessPrice = table.Column<float>(type: "float", nullable: false),
                    FirstClassPrice = table.Column<float>(type: "float", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fares", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Fares",
                columns: new[] { "Id", "BusinessPrice", "EconomyPrice", "FirstClassPrice", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, 300f, 150f, 500f, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 350f, 180f, 580f, new DateTime(2025, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 400f, 200f, 650f, new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 450f, 250f, 750f, new DateTime(2025, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 500f, 300f, 850f, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 6,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 7,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 8,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 9,
                column: "FaresId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 10,
                column: "FaresId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 11,
                column: "FaresId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 12,
                column: "FaresId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 13,
                column: "FaresId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 14,
                column: "FaresId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 15,
                column: "FaresId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Flights_FaresId",
                table: "Flights",
                column: "FaresId");

            migrationBuilder.AddForeignKey(
                name: "FK_Flights_Fares_FaresId",
                table: "Flights",
                column: "FaresId",
                principalTable: "Fares",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Flights_Fares_FaresId",
                table: "Flights");

            migrationBuilder.DropTable(
                name: "Fares");

            migrationBuilder.DropIndex(
                name: "IX_Flights_FaresId",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "FaresId",
                table: "Flights");

            migrationBuilder.AddColumn<float>(
                name: "BusinessPrice",
                table: "Flights",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "EconomyPrice",
                table: "Flights",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FirstClassPrice",
                table: "Flights",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BusinessPrice", "EconomyPrice", "FirstClassPrice" },
                values: new object[] { 300f, 150f, 500f });
        }
    }
}
