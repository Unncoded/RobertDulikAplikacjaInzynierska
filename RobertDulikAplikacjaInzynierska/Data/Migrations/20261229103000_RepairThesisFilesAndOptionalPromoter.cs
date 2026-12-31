using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RobertDulikAplikacjaInzynierska.Data.Migrations
{
    /// <inheritdoc />
    public partial class RepairThesisFilesAndOptionalPromoter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF OBJECT_ID(N'dbo.WersjePracy', N'U') IS NULL " +
                "THROW 51000, N'Table dbo.WersjePracy does not exist.', 1; " +
                "IF COL_LENGTH(N'dbo.WersjePracy', N'TypPliku') IS NULL " +
                "ALTER TABLE dbo.WersjePracy ADD TypPliku nvarchar(max) NULL; " +
                "ELSE ALTER TABLE dbo.WersjePracy ALTER COLUMN TypPliku nvarchar(max) NULL; " +
                "IF COL_LENGTH(N'dbo.WersjePracy', N'NazwaPliku') IS NULL " +
                "ALTER TABLE dbo.WersjePracy ADD NazwaPliku nvarchar(max) NULL; " +
                "ELSE ALTER TABLE dbo.WersjePracy ALTER COLUMN NazwaPliku nvarchar(max) NULL; " +
                "IF COL_LENGTH(N'dbo.WersjePracy', N'Plik') IS NULL " +
                "ALTER TABLE dbo.WersjePracy ADD Plik varbinary(max) NULL; " +
                "ELSE ALTER TABLE dbo.WersjePracy ALTER COLUMN Plik varbinary(max) NULL;");

            migrationBuilder.Sql(
                "IF OBJECT_ID(N'dbo.Promotorzy', N'U') IS NULL " +
                "THROW 51000, N'Table dbo.Promotorzy does not exist.', 1; " +
                "IF OBJECT_ID(N'dbo.Prace', N'U') IS NULL " +
                "THROW 51000, N'Table dbo.Prace does not exist.', 1; " +
                "IF OBJECT_ID(N'dbo.Komentarze', N'U') IS NULL " +
                "THROW 51000, N'Table dbo.Komentarze does not exist.', 1; " +
                "IF COL_LENGTH(N'dbo.Promotorzy', N'Id') IS NULL " +
                "THROW 51000, N'Column dbo.Promotorzy.Id does not exist.', 1; " +
                "IF COL_LENGTH(N'dbo.Prace', N'PromotorId') IS NULL " +
                "THROW 51000, N'Column dbo.Prace.PromotorId does not exist.', 1; " +
                "IF COL_LENGTH(N'dbo.Komentarze', N'PromotorId') IS NULL " +
                "THROW 51000, N'Column dbo.Komentarze.PromotorId does not exist.', 1; " +
                "IF OBJECT_ID(N'dbo.FK_Prace_Promotorzy_PromotorId', N'F') IS NOT NULL " +
                "ALTER TABLE dbo.Prace DROP CONSTRAINT FK_Prace_Promotorzy_PromotorId; " +
                "IF OBJECT_ID(N'dbo.FK_Komentarze_Promotorzy_PromotorId', N'F') IS NOT NULL " +
                "ALTER TABLE dbo.Komentarze DROP CONSTRAINT FK_Komentarze_Promotorzy_PromotorId; " +
                "IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Prace') AND name = N'IX_Prace_PromotorId') " +
                "DROP INDEX IX_Prace_PromotorId ON dbo.Prace; " +
                "IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Komentarze') AND name = N'IX_Komentarze_PromotorId') " +
                "DROP INDEX IX_Komentarze_PromotorId ON dbo.Komentarze; " +
                "DECLARE @promotorIdType sysname; " +
                "SELECT @promotorIdType = TYPE_NAME(user_type_id) FROM sys.columns " +
                "WHERE object_id = OBJECT_ID(N'dbo.Promotorzy') AND name = N'Id'; " +
                "IF @promotorIdType IN (N'tinyint', N'smallint', N'int', N'bigint') " +
                "BEGIN " +
                "ALTER TABLE dbo.Promotorzy DROP CONSTRAINT PK_Promotorzy; " +
                "ALTER TABLE dbo.Promotorzy ADD Id_New nvarchar(450) NULL; " +
                "EXEC(N'UPDATE dbo.Promotorzy SET Id_New = CONVERT(nvarchar(450), Id);'); " +
                "ALTER TABLE dbo.Promotorzy DROP COLUMN Id; " +
                "EXEC sys.sp_rename N'dbo.Promotorzy.Id_New', N'Id', N'COLUMN'; " +
                "EXEC(N'ALTER TABLE dbo.Promotorzy ALTER COLUMN Id nvarchar(450) NOT NULL;'); " +
                "END " +
                "ELSE " +
                "BEGIN " +
                "ALTER TABLE dbo.Promotorzy DROP CONSTRAINT PK_Promotorzy; " +
                "ALTER TABLE dbo.Promotorzy ALTER COLUMN Id nvarchar(450) NOT NULL; " +
                "END; " +
                "ALTER TABLE dbo.Prace ALTER COLUMN PromotorId nvarchar(450) NULL; " +
                "ALTER TABLE dbo.Komentarze ALTER COLUMN PromotorId nvarchar(450) NULL; " +
                "ALTER TABLE dbo.Promotorzy ADD CONSTRAINT PK_Promotorzy PRIMARY KEY (Id); " +
                "CREATE INDEX IX_Prace_PromotorId ON dbo.Prace (PromotorId); " +
                "CREATE INDEX IX_Komentarze_PromotorId ON dbo.Komentarze (PromotorId); " +
                "ALTER TABLE dbo.Prace ADD CONSTRAINT FK_Prace_Promotorzy_PromotorId " +
                "FOREIGN KEY (PromotorId) REFERENCES dbo.Promotorzy (Id); " +
                "ALTER TABLE dbo.Komentarze ADD CONSTRAINT FK_Komentarze_Promotorzy_PromotorId " +
                "FOREIGN KEY (PromotorId) REFERENCES dbo.Promotorzy (Id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new System.NotSupportedException(
                "This migration changes promoter key types and permits null assignments; it cannot be safely reversed without data loss.");
        }
    }
}
