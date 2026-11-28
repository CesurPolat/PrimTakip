using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Seed;

public sealed class DemoEmployeeSeeder(AppDbContext context)
{
    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        Employee[] employees =
        [
            CreateEmployee("SN-1001", "Ahmet Yılmaz", Department.Cutting, new DateOnly(2023, 2, 14)),
            CreateEmployee("SN-1002", "Zeynep Demir", Department.Sewing, new DateOnly(2023, 7, 3)),
            CreateEmployee("SN-1003", "Mehmet Arslan", Department.Packing, new DateOnly(2024, 1, 22)),
            CreateEmployee("SN-1004", "Elif Kaya", Department.Cutting, new DateOnly(2024, 5, 6)),
            CreateEmployee("SN-1005", "Caner Koç", Department.Packing, new DateOnly(2024, 9, 16)),
            CreateEmployee("SN-1006", "Selin Aydın", Department.Sewing, new DateOnly(2025, 3, 10))
        ];

        foreach (var employee in employees)
        {
            var exists = await context.Employees.AnyAsync(
                existing => existing.RegistrationNumber == employee.RegistrationNumber,
                cancellationToken);

            if (!exists)
                context.Employees.Add(employee);
        }

        return await context.SaveChangesAsync(cancellationToken);
    }

    private static Employee CreateEmployee(
        string registrationNumber, string fullName, Department department, DateOnly hireDate)
    {
        return new Employee
        {
            RegistrationNumber = registrationNumber,
            FullName = fullName,
            Department = department,
            HireDate = hireDate
        };
    }
}
