using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class _31122 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TytulPracy",
                table: "Studenci",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TytulPracy",
                table: "Studenci");
        }
    }
}
