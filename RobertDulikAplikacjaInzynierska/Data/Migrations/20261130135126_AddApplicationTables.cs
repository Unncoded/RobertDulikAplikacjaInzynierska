using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Promotorzy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Imie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nazwisko = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotorzy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Studenci",
                columns: table => new
                {
                    Indeks = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Imie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nazwisko = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TytulPracy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studenci", x => x.Indeks);
                });

            migrationBuilder.CreateTable(
                name: "Prace",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndeksStudenta = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Tytul = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ocena = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Zaliczenie = table.Column<bool>(type: "bit", nullable: false),
                    Nowosci = table.Column<bool>(type: "bit", nullable: false),
                    PromotorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prace", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prace_Promotorzy_PromotorId",
                        column: x => x.PromotorId,
                        principalTable: "Promotorzy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Prace_Studenci_IndeksStudenta",
                        column: x => x.IndeksStudenta,
                        principalTable: "Studenci",
                        principalColumn: "Indeks",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WersjePracy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumerWersji = table.Column<int>(type: "int", nullable: false),
                    PracaId = table.Column<int>(type: "int", nullable: false),
                    CzyPromotorWidzial = table.Column<bool>(type: "bit", nullable: false),
                    DataWprowadzenia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Plik = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WersjePracy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WersjePracy_Prace_PracaId",
                        column: x => x.PracaId,
                        principalTable: "Prace",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Komentarze",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WersjaPracyId = table.Column<int>(type: "int", nullable: false),
                    Zawartosc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataWprowadzenia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PromotorId = table.Column<int>(type: "int", nullable: true),
                    IndeksStudenta = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Komentarze", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Komentarze_Promotorzy_PromotorId",
                        column: x => x.PromotorId,
                        principalTable: "Promotorzy",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Komentarze_Studenci_IndeksStudenta",
                        column: x => x.IndeksStudenta,
                        principalTable: "Studenci",
                        principalColumn: "Indeks");
                    table.ForeignKey(
                        name: "FK_Komentarze_WersjePracy_WersjaPracyId",
                        column: x => x.WersjaPracyId,
                        principalTable: "WersjePracy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_IndeksStudenta",
                table: "Komentarze",
                column: "IndeksStudenta");

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_PromotorId",
                table: "Komentarze",
                column: "PromotorId");

            migrationBuilder.CreateIndex(
                name: "IX_Komentarze_WersjaPracyId",
                table: "Komentarze",
                column: "WersjaPracyId");

            migrationBuilder.CreateIndex(
                name: "IX_Prace_IndeksStudenta",
                table: "Prace",
                column: "IndeksStudenta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prace_PromotorId",
                table: "Prace",
                column: "PromotorId");

            migrationBuilder.CreateIndex(
                name: "IX_WersjePracy_PracaId_NumerWersji",
                table: "WersjePracy",
                columns: new[] { "PracaId", "NumerWersji" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Komentarze");

            migrationBuilder.DropTable(
                name: "WersjePracy");

            migrationBuilder.DropTable(
                name: "Prace");

            migrationBuilder.DropTable(
                name: "Promotorzy");

            migrationBuilder.DropTable(
                name: "Studenci");
        }
    }
}
