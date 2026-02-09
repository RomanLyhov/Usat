using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gai.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "СпособОплаты",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "СуммаПлатежа",
                table: "Payment",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "СпособОплаты",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "СуммаПлатежа",
                table: "Payment");
        }
    }
}
