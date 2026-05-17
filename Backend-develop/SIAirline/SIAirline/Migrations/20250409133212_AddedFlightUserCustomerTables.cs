using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddedFlightUserCustomerTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetTokenExpires",
                table: "Users",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Flights",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Schedule",
                table: "Flights",
                type: "varchar(7)",
                maxLength: 7,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                table: "Flights",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidTo",
                table: "Flights",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FirstName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastLogin = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsVerified = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    VerificationToken = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ResetToken = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ResetTokenExpires = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "FirstName", "IsVerified", "LastLogin", "LastName", "PasswordHash", "ResetToken", "ResetTokenExpires", "Username", "VerificationToken" },
                values: new object[,]
                {
                    { 1, "jane.s@siairline.com", "Jane", true, null, "Smith", "$2a$11$kcMAQNFUUOu4RPrrrMPDVeb0aIhu0rpwWpiGjWqjWUQCkDfe/OHbq", "", null, "janes", "" },
                    { 2, "peter.j@siairline.com", "Peter", true, null, "Jones", "$2a$11$dPo2Tc8tRN186GObiheaNOTRnPD4oe1Lzd1WQpzyOMx8kbEXf4hIe", "", null, "peterj", "" }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "AircraftId", "ArrivalDestinationId", "ArrivalTime", "AvailableSeats", "BusinessPrice", "Capacity", "DepartureDestinationId", "DepartureTime", "EconomyPrice", "FirstClassPrice", "FlightNumber", "Schedule", "Status", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, 20, 102, new DateTime(2025, 11, 1, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 20, 102, new DateTime(2025, 11, 2, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 2, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 20, 102, new DateTime(2025, 11, 3, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 3, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 20, 102, new DateTime(2025, 11, 4, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 4, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 20, 102, new DateTime(2025, 11, 5, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 20, 102, new DateTime(2025, 11, 6, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 6, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 20, 102, new DateTime(2025, 11, 7, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 20, 102, new DateTime(2025, 11, 8, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 8, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 20, 102, new DateTime(2025, 11, 9, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 9, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 20, 102, new DateTime(2025, 11, 10, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 20, 102, new DateTime(2025, 11, 11, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 11, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, 20, 102, new DateTime(2025, 11, 12, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, 20, 102, new DateTime(2025, 11, 13, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 13, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, 20, 102, new DateTime(2025, 11, 14, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 14, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, 20, 102, new DateTime(2025, 11, 15, 10, 45, 0, 0, DateTimeKind.Unspecified), 328, 300f, 328, 69, new DateTime(2025, 11, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), 150f, 500f, "SI101", "1234567", 0, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "ResetTokenExpires",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "ResetTokenExpires",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DropColumn(
                name: "ResetTokenExpires",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Schedule",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                table: "Flights");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Flights",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "IsVerified", "LastLogin", "LastName", "PasswordHash", "ResetToken", "Role", "Username", "VerificationToken" },
                values: new object[,]
                {
                    { 3, "jane.s@siairline.com", "Jane", true, null, "Smith", "$2a$11$kcMAQNFUUOu4RPrrrMPDVeb0aIhu0rpwWpiGjWqjWUQCkDfe/OHbq", "", 2, "janes", "" },
                    { 4, "peter.j@siairline.com", "Peter", true, null, "Jones", "$2a$11$dPo2Tc8tRN186GObiheaNOTRnPD4oe1Lzd1WQpzyOMx8kbEXf4hIe", "", 2, "peterj", "" }
                });
        }
    }
}
