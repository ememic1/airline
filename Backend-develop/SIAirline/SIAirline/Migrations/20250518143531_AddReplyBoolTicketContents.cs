using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIAirline.Migrations
{
    /// <inheritdoc />
    public partial class AddReplyBoolTicketContents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAdminReply",
                table: "TicketContents",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAdminReply",
                table: "TicketContents");
        }
    }
}
