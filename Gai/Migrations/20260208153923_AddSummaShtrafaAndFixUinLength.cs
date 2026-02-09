using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gai.Migrations
{
    /// <inheritdoc />
    public partial class AddSummaShtrafaAndFixUinLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "СуммаШтрафа",
                table: "Fine",
                newName: "Сумма_штрафа");

            migrationBuilder.AlterColumn<string>(
                name: "УИН",
                table: "Fine",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AlterColumn<decimal>(
                name: "Сумма_штрафа",
                table: "Fine",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Сумма_штрафа",
                table: "Fine",
                newName: "СуммаШтрафа");

            migrationBuilder.AlterColumn<string>(
                name: "УИН",
                table: "Fine",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "СуммаШтрафа",
                table: "Fine",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");
        }
    }
}
