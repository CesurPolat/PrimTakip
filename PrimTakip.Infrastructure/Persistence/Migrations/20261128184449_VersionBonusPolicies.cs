using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimTakip.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class VersionBonusPolicies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DepartmentBonusPolicies_Department",
                table: "DepartmentBonusPolicies");

            migrationBuilder.DropIndex(
                name: "IX_BonusPolicies_IsDeleted",
                table: "BonusPolicies");

            migrationBuilder.AddColumn<DateOnly>(
                name: "EffectiveFrom",
                table: "DepartmentBonusPolicies",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "EffectiveFrom",
                table: "BonusPolicies",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentBonusPolicies_Department_EffectiveFrom",
                table: "DepartmentBonusPolicies",
                columns: new[] { "Department", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_BonusPolicies_EffectiveFrom",
                table: "BonusPolicies",
                column: "EffectiveFrom");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [dbo].[BonusPolicies] WHERE [IsDeleted] = 0 HAVING COUNT(*) > 1)
                    OR EXISTS (SELECT 1 FROM [dbo].[DepartmentBonusPolicies] WHERE [IsDeleted] = 0
                               GROUP BY [Department] HAVING COUNT(*) > 1)
                    THROW 50001, N'Prim politikası sürümleri varken migration geri alınamaz.', 1;
                """);

            migrationBuilder.DropIndex(
                name: "IX_DepartmentBonusPolicies_Department_EffectiveFrom",
                table: "DepartmentBonusPolicies");

            migrationBuilder.DropIndex(
                name: "IX_BonusPolicies_EffectiveFrom",
                table: "BonusPolicies");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                table: "DepartmentBonusPolicies");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                table: "BonusPolicies");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentBonusPolicies_Department",
                table: "DepartmentBonusPolicies",
                column: "Department",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BonusPolicies_IsDeleted",
                table: "BonusPolicies",
                column: "IsDeleted",
                unique: true,
                filter: "[IsDeleted] = 0");
        }
    }
}
