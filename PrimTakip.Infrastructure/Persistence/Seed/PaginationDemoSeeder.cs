using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Seed;

public sealed class PaginationDemoSeeder(AppDbContext context)
{
    private static readonly DateOnly ProductionDate = new(2026, 11, 25);

    public async Task<(int EmployeesAdded, int ProductionsAdded)> SeedAsync(CancellationToken cancellationToken = default)
    {
        var samples = Enumerable.Range(1, 41)
            .Select(number => (RegistrationNumber: $"PG-{number:000}", FullName: $"Sayfalama Test {number:000}"))
            .ToList();
        var registrationNumbers = samples.Select(sample => sample.RegistrationNumber).ToList();

        var employees = await context.Employees
            .Where(employee => registrationNumbers.Contains(employee.RegistrationNumber))
            .ToListAsync(cancellationToken);

        var employeesByNumber = employees.ToDictionary(employee => employee.RegistrationNumber, StringComparer.OrdinalIgnoreCase);
        var employeeIds = employees.Select(employee => employee.Id).ToList();
        var existingProductionEmployeeIds = (await context.ProductionRecords
            .Where(record => employeeIds.Contains(record.EmployeeId)
                && record.Date == ProductionDate
                && record.Shift == ShiftType.Day)
            .Select(record => record.EmployeeId)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        var employeesAdded = 0;
        var productionsAdded = 0;

        foreach (var sample in samples)
        {
            if (!employeesByNumber.TryGetValue(sample.RegistrationNumber, out var employee))
            {
                employee = new Employee
                {
                    RegistrationNumber = sample.RegistrationNumber,
                    FullName = sample.FullName,
                    Department = Department.Cutting,
                    HireDate = new DateOnly(2025, 1, 1)
                };

                context.Employees.Add(employee);
                employeesAdded++;
            }

            if (employee.IsDeleted || employee.HireDate > ProductionDate || existingProductionEmployeeIds.Contains(employee.Id))
                continue;

            context.ProductionRecords.Add(new ProductionRecord
            {
                Employee = employee,
                Department = employee.Department,
                EmployeeHireDate = employee.HireDate,
                Date = ProductionDate,
                Shift = ShiftType.Day,
                ProducedQuantity = 500
            });
            productionsAdded++;
        }

        await context.SaveChangesAsync(cancellationToken);
        return (employeesAdded, productionsAdded);
    }
}
