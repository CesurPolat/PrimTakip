using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimTakip.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Shift = table.Column<int>(type: "int", nullable: false),
                    ProducedQuantity = table.Column<int>(type: "int", nullable: false),
                    DefectiveQuantity = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionRecords", x => x.Id);
                    table.CheckConstraint("CK_ProductionRecords_Quantities", "[ProducedQuantity] >= 0 AND [DefectiveQuantity] >= 0 AND [DefectiveQuantity] <= [ProducedQuantity]");
                    table.CheckConstraint("CK_ProductionRecords_Shift", "[Shift] IN (1, 2)");
                    table.ForeignKey(
                        name: "FK_ProductionRecords_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRecords_EmployeeId_Date_Shift",
                table: "ProductionRecords",
                columns: new[] { "EmployeeId", "Date", "Shift" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionRecords");
        }
    }
}
