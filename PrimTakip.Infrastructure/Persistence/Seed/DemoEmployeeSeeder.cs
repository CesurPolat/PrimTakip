using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Seed;

public sealed class DemoEmployeeSeeder(AppDbContext context)
{
    private static readonly (string RegistrationNumber, string FullName, Department Department, DateOnly HireDate)[] Samples =
    [
        ("SN-1001", "Ahmet Yılmaz", Department.Cutting, new(2023, 2, 14)),
        ("SN-1002", "Zeynep Demir", Department.Sewing, new(2023, 7, 3)),
        ("SN-1003", "Mehmet Arslan", Department.Packing, new(2024, 1, 22)),
        ("SN-1004", "Elif Kaya", Department.Cutting, new(2024, 5, 6)),
        ("SN-1005", "Caner Koç", Department.Packing, new(2024, 9, 16)),
        ("SN-1006", "Selin Aydın", Department.Sewing, new(2025, 3, 10)),
        ("SN-1007", "Merve Yıldız", Department.Sewing, new(2022, 11, 14)),
        ("SN-1008", "Emre Aksoy", Department.Cutting, new(2023, 4, 17)),
        ("SN-1009", "Büşra Kılıç", Department.Packing, new(2024, 2, 26)),
        ("SN-1010", "Oğuz Özkan", Department.Cutting, new(2024, 10, 7)),
        ("SN-1011", "Derya Şahin", Department.Sewing, new(2025, 1, 13)),
        ("SN-1012", "Kerem Kurt", Department.Packing, new(2025, 6, 16)),
        ("SN-1013", "Gizem Çelik", Department.Cutting, new(2025, 11, 3)),
        ("SN-1014", "Burak Güneş", Department.Sewing, new(2026, 4, 20)),
        ("SN-1015", "Aslı Doğan", Department.Packing, new(2026, 8, 24)),
        ("SN-1016", "Ayşe Tekin", Department.Cutting, new(2026, 11, 9)),
        ("SN-1017", "Yusuf Polat", Department.Sewing, new(2026, 11, 16)),
        ("SN-1018", "Sude Kara", Department.Packing, new(2026, 11, 23))
    ];

    internal static List<string> RegistrationNumbers => Samples.Select(sample => sample.RegistrationNumber).ToList();

    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        var registrationNumbers = RegistrationNumbers;
        var existingNumbers = (await context.Employees
            .Where(employee => registrationNumbers.Contains(employee.RegistrationNumber))
            .Select(employee => employee.RegistrationNumber)
            .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var employees = Samples
            .Where(sample => !existingNumbers.Contains(sample.RegistrationNumber))
            .Select(sample => new Employee
            {
                RegistrationNumber = sample.RegistrationNumber,
                FullName = sample.FullName,
                Department = sample.Department,
                HireDate = sample.HireDate
            });

        context.Employees.AddRange(employees);
        return await context.SaveChangesAsync(cancellationToken);
    }
}
