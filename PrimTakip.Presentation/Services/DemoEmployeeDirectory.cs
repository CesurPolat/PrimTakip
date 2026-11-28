using PrimTakip.Domain.Enums;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Services;

public sealed class DemoEmployeeDirectory
{
    private readonly object _gate = new();
    private readonly Dictionary<int, EmployeeListItem> _employees = new()
    {
        [1] = new(1, "SN-1001", "Ahmet Yılmaz", Department.Cutting, new(2023, 2, 14)),
        [2] = new(2, "SN-1002", "Zeynep Demir", Department.Sewing, new(2023, 7, 3)),
        [3] = new(3, "SN-1003", "Mehmet Arslan", Department.Packing, new(2024, 1, 22)),
        [4] = new(4, "SN-1004", "Elif Kaya", Department.Cutting, new(2024, 5, 6)),
        [5] = new(5, "SN-1005", "Caner Koç", Department.Packing, new(2024, 9, 16)),
        [6] = new(6, "SN-1006", "Selin Aydın", Department.Sewing, new(2025, 3, 10))
    };
    private int _nextId = 7;

    public List<EmployeeListItem> GetAll()
    {
        lock (_gate)
            return _employees.Values.OrderBy(employee => employee.Id).ToList();
    }

    public EmployeeListItem? Find(int id)
    {
        lock (_gate)
            return _employees.GetValueOrDefault(id);
    }

    public bool TrySave(int? id, EmployeeFormViewModel validatedForm)
    {
        var registrationNumber = validatedForm.RegistrationNumber.Trim();
        var fullName = validatedForm.FullName.Trim();

        lock (_gate)
        {
            if (_employees.Values.Any(employee => employee.Id != id &&
                    string.Equals(employee.RegistrationNumber, registrationNumber, StringComparison.OrdinalIgnoreCase)))
                return false;

            var employeeId = id ?? _nextId++;
            _employees[employeeId] = new EmployeeListItem(employeeId, registrationNumber, fullName,
                validatedForm.Department!.Value, validatedForm.HireDate!.Value);
            return true;
        }
    }
}
