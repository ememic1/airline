using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddLoyaltyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "BronzeTierDiscount",
                table: "Fares",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DiamondTierDiscount",
                table: "Fares",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "GoldTierDiscount",
                table: "Fares",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PlatinumTierDiscount",
                table: "Fares",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "SilverTierDiscount",
                table: "Fares",
                type: "float",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<int>(
                name: "LoyaltyId",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Loyalty",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Points = table.Column<double>(type: "double", nullable: false),
                    Class = table.Column<int>(type: "int", nullable: false),
                    BookingCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loyalty", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Loyalty",
                columns: new[] { "Id", "Points", "Class", "BookingCount" },
                values: new object[,]
                {
                    { 1, 0.0, 0, 0 },
                    { 2, 0.0, 0, 0 },
                    { 3, 0.0, 0, 0 },
                    { 4, 0.0, 0, 0 },
                    { 5, 0.0, 0, 0 },
                    { 6, 0.0, 0, 0 },
                    { 7, 0.0, 0, 0 },
                    { 8, 0.0, 0, 0 },
                    { 9, 0.0, 0, 0 },
                    { 10, 0.0, 0, 0 },
                    { 11, 0.0, 0, 0 },
                    { 12, 0.0, 0, 0 },
                    { 13, 0.0, 0, 0 },
                    { 14, 0.0, 0, 0 },
                    { 15, 0.0, 0, 0 },
                    { 16, 0.0, 0, 0 },
                    { 17, 0.0, 0, 0 },
                    { 18, 0.0, 0, 0 },
                    { 19, 0.0, 0, 0 },
                    { 20, 0.0, 0, 0 },
                    { 21, 0.0, 0, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1,
                column: "LoyaltyId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2,
                column: "LoyaltyId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3,
                column: "LoyaltyId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4,
                column: "LoyaltyId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 5,
                column: "LoyaltyId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 6,
                column: "LoyaltyId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 7,
                column: "LoyaltyId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 8,
                column: "LoyaltyId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 9,
                column: "LoyaltyId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 10,
                column: "LoyaltyId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 11,
                column: "LoyaltyId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 12,
                column: "LoyaltyId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 13,
                column: "LoyaltyId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 14,
                column: "LoyaltyId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 15,
                column: "LoyaltyId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 16,
                column: "LoyaltyId",
                value: 16);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 17,
                column: "LoyaltyId",
                value: 17);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 18,
                column: "LoyaltyId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 19,
                column: "LoyaltyId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 20,
                column: "LoyaltyId",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 21,
                column: "LoyaltyId",
                value: 21);

            migrationBuilder.UpdateData(
                table: "Fares",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BronzeTierDiscount", "DiamondTierDiscount", "GoldTierDiscount", "PlatinumTierDiscount", "SilverTierDiscount" },
                values: new object[] { 0f, 0f, 0f, 0f, 0f });

            migrationBuilder.UpdateData(
                table: "Fares",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BronzeTierDiscount", "DiamondTierDiscount", "GoldTierDiscount", "PlatinumTierDiscount", "SilverTierDiscount" },
                values: new object[] { 0f, 0f, 0f, 0f, 0f });

            migrationBuilder.UpdateData(
                table: "Fares",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BronzeTierDiscount", "DiamondTierDiscount", "GoldTierDiscount", "PlatinumTierDiscount", "SilverTierDiscount" },
                values: new object[] { 0f, 0f, 0f, 0f, 0f });

            migrationBuilder.UpdateData(
                table: "Fares",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BronzeTierDiscount", "DiamondTierDiscount", "GoldTierDiscount", "PlatinumTierDiscount", "SilverTierDiscount" },
                values: new object[] { 0f, 0f, 0f, 0f, 0f });

            migrationBuilder.UpdateData(
                table: "Fares",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BronzeTierDiscount", "DiamondTierDiscount", "GoldTierDiscount", "PlatinumTierDiscount", "SilverTierDiscount" },
                values: new object[] { 0f, 0f, 0f, 0f, 0f });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_LoyaltyId",
                table: "Customers",
                column: "LoyaltyId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Loyalty_LoyaltyId",
                table: "Customers",
                column: "LoyaltyId",
                principalTable: "Loyalty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Loyalty_LoyaltyId",
                table: "Customers");

            migrationBuilder.DropTable(
                name: "Loyalty");

            migrationBuilder.DropIndex(
                name: "IX_Customers_LoyaltyId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "BronzeTierDiscount",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "DiamondTierDiscount",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "GoldTierDiscount",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "PlatinumTierDiscount",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "SilverTierDiscount",
                table: "Fares");

            migrationBuilder.DropColumn(
                name: "LoyaltyId",
                table: "Customers");
        }
    }
}
