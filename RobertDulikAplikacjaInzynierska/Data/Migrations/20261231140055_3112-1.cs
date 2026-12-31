using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class _31121 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prace_IndeksStudenta",
                table: "Prace");

            migrationBuilder.DropColumn(
                name: "TytulPracy",
                table: "Studenci");

            migrationBuilder.DropColumn(
                name: "Nowosci",
                table: "Prace");

            migrationBuilder.AlterColumn<bool>(
                name: "CzyPromotorWidzial",
                table: "WersjePracy",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "KiedyPromotorWidzial",
                table: "WersjePracy",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StopienPracy",
                table: "Prace",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prace_IndeksStudenta",
                table: "Prace",
                column: "IndeksStudenta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prace_IndeksStudenta",
                table: "Prace");

            migrationBuilder.DropColumn(
                name: "KiedyPromotorWidzial",
                table: "WersjePracy");

            migrationBuilder.DropColumn(
                name: "StopienPracy",
                table: "Prace");

            migrationBuilder.AlterColumn<bool>(
                name: "CzyPromotorWidzial",
                table: "WersjePracy",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TytulPracy",
                table: "Studenci",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Nowosci",
                table: "Prace",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Prace_IndeksStudenta",
                table: "Prace",
                column: "IndeksStudenta",
                unique: true);
        }
    }
}
