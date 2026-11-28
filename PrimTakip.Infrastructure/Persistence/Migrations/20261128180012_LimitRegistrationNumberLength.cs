using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimTakip.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LimitRegistrationNumberLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [dbo].[Employees] WHERE DATALENGTH([RegistrationNumber]) > 64)
                    THROW 50001, N'32 karakteri aşan sicil numaraları var. Migration uygulanmadı.', 1;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Employees",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                collation: "Latin1_General_100_CI_AS_SC",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldCollation: "Latin1_General_100_CI_AS_SC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Employees",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                collation: "Latin1_General_100_CI_AS_SC",
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32,
                oldCollation: "Latin1_General_100_CI_AS_SC");
        }
    }
}
