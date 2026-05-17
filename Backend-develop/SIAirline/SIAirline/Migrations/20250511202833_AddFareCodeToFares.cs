using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddFareCodeToFares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FareCode",
                table: "Fares",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
            
            migrationBuilder.Sql("UPDATE Fares SET FareCode = CONCAT('fare_', Id);");
            
            migrationBuilder.CreateIndex(
                name: "IX_Fares_FareCode",
                table: "Fares",
                column: "FareCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Fares_FareCode",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "FareCode",
                table: "Fares");
        }
    }
}
