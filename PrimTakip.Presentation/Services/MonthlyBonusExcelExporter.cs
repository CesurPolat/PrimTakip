using System.Globalization;
using ClosedXML.Excel;
using PrimTakip.Application.DTOs.Reports;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Services;

public sealed class MonthlyBonusExcelExporter
{
    public byte[] Export(MonthlyBonusReportDto report)
    {
        const int headerRow = 6;
        const int bonusColumn = 5;

        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("Aylık Prim Raporu");

        sheet.Range("A1:E1").Merge();
        sheet.Cell("A1").Value = "Aylık Prim Raporu";
        sheet.Row(1).Style.Font.Bold = true;
        sheet.Row(1).Style.Font.FontSize = 16;
        sheet.Row(1).Height = 25;

        sheet.Cell("A2").Value = "Ay";
        sheet.Cell("B2").Value = report.Month.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        sheet.Cell("A3").Value = "Bölüm";
        sheet.Cell("B3").Value = report.Department is { } department
            ? EmployeeDepartments.Label(department)
            : "Tüm bölümler";

        sheet.Range("A4:C4").Merge();
        sheet.Cell("A4").Value = "Toplam ödenecek prim (TL)";
        sheet.Cell("E4").Value = report.TotalPayable;
        var summary = sheet.Range("A4:E4");
        summary.Style.Font.Bold = true;
        summary.Style.Fill.BackgroundColor = XLColor.FromHtml("#DDF3EE");
        sheet.Cell("E4").Style.NumberFormat.Format = "#,##0.00";

        sheet.Cell(headerRow, 1).Value = "Sicil no";
        sheet.Cell(headerRow, 2).Value = "Personel";
        sheet.Cell(headerRow, 3).Value = "Bölüm";
        sheet.Cell(headerRow, 4).Value = "Toplam net adet";
        sheet.Cell(headerRow, bonusColumn).Value = "Ödenecek prim (TL)";
        var header = sheet.Range(headerRow, 1, headerRow, bonusColumn);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.FromHtml("#173C4C");
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0EDF2");
        sheet.Row(headerRow).Height = 20;

        var row = headerRow + 1;
        foreach (var employee in report.Employees)
        {
            sheet.Cell(row, 1).Value = employee.RegistrationNumber;
            sheet.Cell(row, 2).Value = employee.FullName;
            sheet.Cell(row, 3).Value = EmployeeDepartments.Label(employee.Department);
            sheet.Cell(row, 4).Value = employee.Result.TotalNetQuantity;
            sheet.Cell(row, bonusColumn).Value = employee.Result.FinalBonus;
            row++;
        }

        if (row > headerRow + 1)
        {
            sheet.Range(headerRow + 1, 4, row - 1, 4).Style.NumberFormat.Format = "#,##0";
            sheet.Range(headerRow + 1, bonusColumn, row - 1, bonusColumn).Style.NumberFormat.Format = "#,##0.00";
            sheet.Range(headerRow, 1, row - 1, bonusColumn).SetAutoFilter();
        }

        sheet.Column(1).Width = 17;
        sheet.Column(2).Width = 36;
        sheet.Column(3).Width = 18;
        sheet.Column(4).Width = 22;
        sheet.Column(bonusColumn).Width = 26;
        sheet.SheetView.FreezeRows(headerRow);

        using var output = new MemoryStream();
        workbook.SaveAs(output);
        return output.ToArray();
    }
}
