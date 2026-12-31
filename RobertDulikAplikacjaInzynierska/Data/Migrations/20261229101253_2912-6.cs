using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class _29126 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Promotorzy",
                keyColumn: "Id",
                keyValue: "99999");

            migrationBuilder.InsertData(
                table: "Promotorzy",
                columns: new[] { "Id", "Imie", "Mail", "Nazwisko" },
                values: new object[] { "222222", "Testowy", null, "Promotor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Promotorzy",
                keyColumn: "Id",
                keyValue: "222222");

            migrationBuilder.InsertData(
                table: "Promotorzy",
                columns: new[] { "Id", "Imie", "Mail", "Nazwisko" },
                values: new object[] { "99999", "Testowy", null, "Promotor" });
        }
    }
}
