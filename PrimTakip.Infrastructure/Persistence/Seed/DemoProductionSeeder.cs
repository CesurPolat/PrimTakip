using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Seed;

public sealed class DemoProductionSeeder(AppDbContext context)
{
    private static readonly DateOnly FirstDate = new(2026, 10, 1);
    private static readonly DateOnly LastDate = new(2026, 11, 28);

    private static readonly Dictionary<(string RegistrationNumber, DateOnly Date), (ShiftType Shift, int Produced, int Defective)>
        OriginalSamples = new()
        {
            [("SN-1001", new(2026, 11, 28))] = (ShiftType.Day, 1300, 20),
            [("SN-1002", new(2026, 11, 28))] = (ShiftType.Day, 970, 10),
            [("SN-1003", new(2026, 11, 27))] = (ShiftType.Night, 1560, 20),
            [("SN-1004", new(2026, 11, 26))] = (ShiftType.Day, 410, 8),
            [("SN-1005", new(2026, 11, 25))] = (ShiftType.Night, 610, 30),
            [("SN-1006", new(2026, 11, 24))] = (ShiftType.Night, 280, 20)
        };

    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        var registrationNumbers = DemoEmployeeSeeder.RegistrationNumbers;
        var employeeOrder = registrationNumbers.Select((number, index) => (number, index))
            .ToDictionary(entry => entry.number, entry => entry.index, StringComparer.OrdinalIgnoreCase);
        var employees = await context.Employees.AsNoTracking()
            .Where(employee => !employee.IsDeleted && registrationNumbers.Contains(employee.RegistrationNumber))
            .ToListAsync(cancellationToken);

        if (employees.Count == 0)
            return 0;

        var employeeIds = employees.Select(employee => employee.Id).ToList();
        var existing = (await context.ProductionRecords
            .Where(record => employeeIds.Contains(record.EmployeeId) && record.Date >= FirstDate && record.Date <= LastDate)
            .Select(record => new { record.EmployeeId, record.Date, record.Shift })
            .ToListAsync(cancellationToken))
            .Select(record => (record.EmployeeId, record.Date, record.Shift))
            .ToHashSet();

        foreach (var employee in employees)
        {
            var employeeIndex = employeeOrder[employee.RegistrationNumber];
            foreach (var record in GenerateRecords(employee, employeeIndex))
            {
                if (existing.Add((record.EmployeeId, record.Date, record.Shift)))
                    context.ProductionRecords.Add(record);
            }
        }

        return await context.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<ProductionRecord> GenerateRecords(Employee employee, int employeeIndex)
    {
        var (typicalOutput, variation) = employee.Department switch
        {
            Department.Cutting => (440, 112),
            Department.Sewing => (285, 74),
            Department.Packing => (660, 156),
            _ => throw new ArgumentOutOfRangeException(nameof(employee), "Bilinmeyen personel bölümü.")
        };

        for (var date = FirstDate; date <= LastDate; date = date.AddDays(1))
        {
            if (date < employee.HireDate)
                continue;

            var key = (employee.RegistrationNumber.ToUpperInvariant(), date);
            if (!OriginalSamples.TryGetValue(key, out var sample))
            {
                var week = date.DayNumber / 7;
                var day = date.DayNumber - FirstDate.DayNumber;
                if (date.DayOfWeek == DayOfWeek.Sunday
                    || (date.DayOfWeek == DayOfWeek.Saturday && (week + employeeIndex) % 3 != 0)
                    || (day * 13 + employeeIndex * 7) % 29 == 0)
                    continue;

                var shift = (week + employeeIndex) % 2 == 0 ? ShiftType.Day : ShiftType.Night;
                var produced = typicalOutput - variation + (day * 83 + employeeIndex * 137) % (2 * variation + 1);

                if (date.DayNumber - employee.HireDate.DayNumber < 10)
                    produced = produced * 3 / 4;

                if ((day * 7 + employeeIndex * 11) % 61 == 0)
                    produced = 0;

                var highDefectRate = (day * 3 + employeeIndex * 7) % 17 == 0;
                var defectPercent = highDefectRate ? 7 + (day + employeeIndex) % 5 : 1 + (day + employeeIndex) % 4;
                sample = (shift, produced, produced * defectPercent / 100);
            }

            yield return new ProductionRecord
            {
                EmployeeId = employee.Id,
                Department = employee.Department,
                EmployeeHireDate = employee.HireDate,
                Date = date,
                Shift = sample.Shift,
                ProducedQuantity = sample.Produced,
                DefectiveQuantity = sample.Defective
            };
        }
    }
}
