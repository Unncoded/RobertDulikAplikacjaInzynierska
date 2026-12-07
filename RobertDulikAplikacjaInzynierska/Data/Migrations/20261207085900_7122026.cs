using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class _7122026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Promotorzy",
                columns: new[] { "Id", "Imie", "Mail", "Nazwisko" },
                values: new object[] { 1, "Nieprzypisany", null, "Promotor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Promotorzy",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
