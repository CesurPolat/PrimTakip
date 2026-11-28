using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PrimTakip.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBonusPolicies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BonusPolicies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaxDefectRate = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    NightShiftMultiplier = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    AdaptationPeriodDays = table.Column<int>(type: "int", nullable: false),
                    AdaptationTargetMultiplier = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    MonthlyBonusLimit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentBonusPolicies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Department = table.Column<int>(type: "int", nullable: false),
                    Target = table.Column<int>(type: "int", nullable: false),
                    UnitBonus = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentBonusPolicies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BonusPolicies",
                columns: new[] { "Id", "AdaptationPeriodDays", "AdaptationTargetMultiplier", "CreatedDate", "IsDeleted", "MaxDefectRate", "ModifiedDate", "MonthlyBonusLimit", "NightShiftMultiplier" },
                values: new object[] { 1, 30, 0.70m, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 0.05m, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000m, 1.20m });

            migrationBuilder.InsertData(
                table: "DepartmentBonusPolicies",
                columns: new[] { "Id", "CreatedDate", "Department", "IsDeleted", "ModifiedDate", "Target", "UnitBonus" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, false, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 400, 0.80m },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, false, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 250, 1.50m },
                    { 3, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, false, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 600, 0.40m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusPolicies_IsDeleted",
                table: "BonusPolicies",
                column: "IsDeleted",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentBonusPolicies_Department",
                table: "DepartmentBonusPolicies",
                column: "Department",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusPolicies");

            migrationBuilder.DropTable(
                name: "DepartmentBonusPolicies");
        }
    }
}
