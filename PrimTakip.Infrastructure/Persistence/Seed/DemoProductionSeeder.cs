using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Seed;

public sealed class DemoProductionSeeder(AppDbContext context)
{
    private static readonly (string RegistrationNumber, DateOnly Date, ShiftType Shift, int Produced, int Defective)[] Samples =
    [
        ("SN-1001", new DateOnly(2026, 11, 28), ShiftType.Day, 1300, 20),
        ("SN-1002", new DateOnly(2026, 11, 28), ShiftType.Day, 970, 10),
        ("SN-1003", new DateOnly(2026, 11, 27), ShiftType.Night, 1560, 20),
        ("SN-1004", new DateOnly(2026, 11, 26), ShiftType.Day, 410, 8),
        ("SN-1005", new DateOnly(2026, 11, 25), ShiftType.Night, 610, 30),
        ("SN-1006", new DateOnly(2026, 11, 24), ShiftType.Night, 280, 20)
    ];

    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        foreach (var sample in Samples)
        {
            var employeeId = await context.Employees
                .Where(employee => employee.RegistrationNumber == sample.RegistrationNumber
                    && !employee.IsDeleted && employee.HireDate <= sample.Date)
                .Select(employee => (int?)employee.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (employeeId is null)
                continue;

            var exists = await context.ProductionRecords.AnyAsync(
                record => record.EmployeeId == employeeId.Value
                    && record.Date == sample.Date
                    && record.Shift == sample.Shift,
                cancellationToken);

            if (exists)
                continue;

            context.ProductionRecords.Add(new ProductionRecord
            {
                EmployeeId = employeeId.Value,
                Date = sample.Date,
                Shift = sample.Shift,
                ProducedQuantity = sample.Produced,
                DefectiveQuantity = sample.Defective
            });
        }

        return await context.SaveChangesAsync(cancellationToken);
    }
}
