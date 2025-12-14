using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gai.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDriverModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Article",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Номер_статьи = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Минимальная_сумма_штрафа = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Article__3213E83F46E8898C", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Driver",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ФИО = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Номер_водительского_удостоверения = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ДатаРождения = table.Column<DateTime>(type: "datetime2", fixedLength: true, maxLength: 10, nullable: true),
                    Адрес = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    Телефон = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    ДатаВыдачиПрав = table.Column<DateTime>(type: "datetime2", fixedLength: true, maxLength: 10, nullable: true),
                    ДатаОкончанияПрав = table.Column<DateTime>(type: "datetime2", fixedLength: true, maxLength: 10, nullable: true),
                    КатегорииПрав = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    Статус = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Driver__3213E83FC167B9A1", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PoliceOfficer",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ФИО = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Номер_жетона = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PoliceOf__3213E83F7C1C9D97", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicle",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_владельца = table.Column<int>(type: "int", nullable: false),
                    Государственный_номер = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    VIN = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Vehicle__3213E83F40691B02", x => x.id);
                    table.ForeignKey(
                        name: "FK__Vehicle__ID_влад__29572725",
                        column: x => x.ID_владельца,
                        principalTable: "Driver",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Fine",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    УИН = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ID_водителя = table.Column<int>(type: "int", nullable: false),
                    ID_транспортного_средства = table.Column<int>(type: "int", nullable: false),
                    ID_сотрудника = table.Column<int>(type: "int", nullable: false),
                    ID_статьи = table.Column<int>(type: "int", nullable: false),
                    Дата_нарушения = table.Column<DateOnly>(type: "date", nullable: false),
                    Статус_оплаты = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, defaultValue: "не оплачен")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Fine__3213E83FF37C7FD7", x => x.id);
                    table.ForeignKey(
                        name: "FK__Fine__ID_водител__34C8D9D1",
                        column: x => x.ID_водителя,
                        principalTable: "Driver",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Fine__ID_сотрудн__36B12243",
                        column: x => x.ID_сотрудника,
                        principalTable: "PoliceOfficer",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Fine__ID_статьи__37A5467C",
                        column: x => x.ID_статьи,
                        principalTable: "Article",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Fine__ID_транспо__35BCFE0A",
                        column: x => x.ID_транспортного_средства,
                        principalTable: "Vehicle",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_штрафа = table.Column<int>(type: "int", nullable: false),
                    Дата_платежа = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payment__3213E83F9A556E18", x => x.id);
                    table.ForeignKey(
                        name: "FK__Payment__ID_штра__3A81B327",
                        column: x => x.ID_штрафа,
                        principalTable: "Fine",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UQ__Article__C8A5F277DAB61EDE",
                table: "Article",
                column: "Номер_статьи",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Driver__BF790C78C31DF3F5",
                table: "Driver",
                column: "Номер_водительского_удостоверения",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fine_ID_водителя",
                table: "Fine",
                column: "ID_водителя");

            migrationBuilder.CreateIndex(
                name: "IX_Fine_ID_сотрудника",
                table: "Fine",
                column: "ID_сотрудника");

            migrationBuilder.CreateIndex(
                name: "IX_Fine_ID_статьи",
                table: "Fine",
                column: "ID_статьи");

            migrationBuilder.CreateIndex(
                name: "IX_Fine_ID_транспортного_средства",
                table: "Fine",
                column: "ID_транспортного_средства");

            migrationBuilder.CreateIndex(
                name: "UQ__Fine__A9B34C7ED31A5DAE",
                table: "Fine",
                column: "УИН",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ID_штрафа",
                table: "Payment",
                column: "ID_штрафа");

            migrationBuilder.CreateIndex(
                name: "UQ__PoliceOf__00CFAA33C381A4A9",
                table: "PoliceOfficer",
                column: "Номер_жетона",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_ID_владельца",
                table: "Vehicle",
                column: "ID_владельца");

            migrationBuilder.CreateIndex(
                name: "UQ__Vehicle__5C70EAA04E42009A",
                table: "Vehicle",
                column: "Государственный_номер",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Vehicle__C5DF234C714870AC",
                table: "Vehicle",
                column: "VIN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Fine");

            migrationBuilder.DropTable(
                name: "PoliceOfficer");

            migrationBuilder.DropTable(
                name: "Article");

            migrationBuilder.DropTable(
                name: "Vehicle");

            migrationBuilder.DropTable(
                name: "Driver");
        }
    }
}
