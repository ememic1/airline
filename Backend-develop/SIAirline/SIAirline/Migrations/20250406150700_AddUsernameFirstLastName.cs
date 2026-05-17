using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddUsernameFirstLastName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Users",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Users",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Users",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FirstName", "LastName", "PasswordHash", "Username" },
                values: new object[] { "Admin", "User", "$2a$11$Nlgl9N78B0OdDUDEXPJtNebTWMs3bKHFGeLfdS18uEeP0Y5s2J7aW", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FirstName", "LastName", "PasswordHash", "Username" },
                values: new object[] { "John", "Doe", "$2a$11$CxkIX3QWITxGrkYjIxKoCu8VnV7Hd4wz3QP8Ttvjmq5nOaT02Sir6", "johnd" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FirstName", "LastName", "PasswordHash", "Username" },
                values: new object[] { "Jane", "Smith", "$2a$11$kcMAQNFUUOu4RPrrrMPDVeb0aIhu0rpwWpiGjWqjWUQCkDfe/OHbq", "janes" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FirstName", "LastName", "PasswordHash", "Username" },
                values: new object[] { "Peter", "Jones", "$2a$11$dPo2Tc8tRN186GObiheaNOTRnPD4oe1Lzd1WQpzyOMx8kbEXf4hIe", "peterj" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Admin", "$2a$11$RYWmV2ov4baTjnQrjpi8WuyHYpHYEPFpnM0OZs7bIXL79XYUuLcfW" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "John Doe", "$2a$11$AlHGDrqIRnlIbmTpSVU.xegFenc.8qknDzbfcL9.4NitfIxxgqXLm" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Jane Smith", "$2a$11$BEDYEtHb9BKPw8U//vOqmeK1xrfo15PmLwpUG6hwNSJi.IA5lhie2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Peter Jones", "$2a$11$4UBjZHcMC1J36wrSpZn2O.10Uz9lGz/rwXQ5mUBHX6ju96PsQdBgC" });
        }
    }
}
