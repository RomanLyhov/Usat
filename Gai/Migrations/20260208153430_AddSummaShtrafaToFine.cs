using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gai.Migrations
{
    /// <inheritdoc />
    public partial class AddSummaShtrafaToFine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "СуммаШтрафа",
                table: "Fine",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "СуммаШтрафа",
                table: "Fine");
        }
    }
}
