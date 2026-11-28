using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimTakip.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PreserveProductionSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Department",
                table: "ProductionRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "EmployeeHireDate",
                table: "ProductionRecords",
                type: "date",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE production
                SET production.[Department] = employee.[Department],
                    production.[EmployeeHireDate] = employee.[HireDate]
                FROM [dbo].[ProductionRecords] AS production
                INNER JOIN [dbo].[Employees] AS employee ON employee.[Id] = production.[EmployeeId];
                """);

            migrationBuilder.AlterColumn<int>(
                name: "Department", table: "ProductionRecords", type: "int",
                nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EmployeeHireDate", table: "ProductionRecords", type: "date",
                nullable: false, oldClrType: typeof(DateOnly), oldType: "date", oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProductionRecords_Department",
                table: "ProductionRecords",
                sql: "[Department] IN (1, 2, 3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ProductionRecords_Department",
                table: "ProductionRecords");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "ProductionRecords");

            migrationBuilder.DropColumn(
                name: "EmployeeHireDate",
                table: "ProductionRecords");
        }
    }
}
