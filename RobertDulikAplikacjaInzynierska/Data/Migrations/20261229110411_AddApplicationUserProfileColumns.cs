using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationUserProfileColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL THROW 51000, N'Table dbo.AspNetUsers does not exist.', 1;""");

            migrationBuilder.Sql("""EXEC(N'IF COL_LENGTH(N''dbo.AspNetUsers'', N''IdProm'') IS NULL ALTER TABLE dbo.AspNetUsers ADD IdProm nvarchar(max) NULL; ELSE ALTER TABLE dbo.AspNetUsers ALTER COLUMN IdProm nvarchar(max) NULL;');""");
            migrationBuilder.Sql("""EXEC(N'IF COL_LENGTH(N''dbo.AspNetUsers'', N''Indeks'') IS NULL ALTER TABLE dbo.AspNetUsers ADD Indeks nvarchar(max) NULL; ELSE ALTER TABLE dbo.AspNetUsers ALTER COLUMN Indeks nvarchar(max) NULL;');""");
            migrationBuilder.Sql("""EXEC(N'IF COL_LENGTH(N''dbo.AspNetUsers'', N''Mail'') IS NULL ALTER TABLE dbo.AspNetUsers ADD Mail nvarchar(max) NULL; ELSE ALTER TABLE dbo.AspNetUsers ALTER COLUMN Mail nvarchar(max) NULL;');""");
            migrationBuilder.Sql("""EXEC(N'IF COL_LENGTH(N''dbo.AspNetUsers'', N''Surname'') IS NULL ALTER TABLE dbo.AspNetUsers ADD Surname nvarchar(max) NULL; ELSE ALTER TABLE dbo.AspNetUsers ALTER COLUMN Surname nvarchar(max) NULL;');""");

            migrationBuilder.Sql("""EXEC(N'IF COL_LENGTH(N''dbo.AspNetUsers'', N''Name'') IS NULL ALTER TABLE dbo.AspNetUsers ADD Name nvarchar(max) NULL;');""");
            migrationBuilder.Sql("""EXEC(N'UPDATE dbo.AspNetUsers SET Name = N'''' WHERE Name IS NULL;');""");
            migrationBuilder.Sql("""EXEC(N'ALTER TABLE dbo.AspNetUsers ALTER COLUMN Name nvarchar(max) NOT NULL;');""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new System.NotSupportedException(
                "This repair migration preserves existing user data and cannot safely remove profile columns during rollback.");
        }
    }
}
