using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class _27127 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Promotorzy",
                columns: new[] { "Id", "Imie", "Mail", "Nazwisko" },
                values: new object[] { "placeholder", "Testowy", null, "Promotor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Promotorzy",
                keyColumn: "Id",
                keyValue: "placeholder");
        }
    }
}
