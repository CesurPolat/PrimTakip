using PrimTakip.Application.DTOs.Reports;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Results;
using PrimTakip.Domain.Services;

namespace PrimTakip.Application.Services.Reports;

public sealed class BonusReportService(
    IEmployeeRepository employees,
    IProductionRepository production,
    IBonusPolicyRepository bonusPolicies,
    IDepartmentBonusPolicyRepository departmentPolicies,
    BonusCalculator calculator) : IBonusReportService
{
    public async Task<MonthlyBonusReportDto> GetMonthlyReportAsync(
        DateOnly month,
        Department? department,
        CancellationToken cancellationToken = default)
    {
        month = new DateOnly(month.Year, month.Month, 1);
        var activeEmployees = await employees.ListAsync(null, null, cancellationToken);
        var records = await production.GetByMonthAsync(month.Year, month.Month, cancellationToken);
        var policies = await GetPoliciesAsync(month, cancellationToken);
        var recordsByEmployee = records.ToLookup(record => record.EmployeeId);

        var reportedEmployees = records.Select(record => record.Employee).Concat(activeEmployees)
            .DistinctBy(employee => employee.Id)
            .OrderBy(employee => employee.FullName)
            .ThenBy(employee => employee.Id);
        var results = new List<EmployeeBonusSummaryDto>();

        foreach (var employee in reportedEmployees)
        {
            var work = recordsByEmployee[employee.Id];
            var lastRecord = work.MaxBy(record => (record.Date, record.Shift, record.Id));
            var reportDepartment = lastRecord?.Department ?? employee.Department;
            if (department.HasValue && department.Value != reportDepartment)
                continue;

            var daily = work.Select(record => calculator.CalculateDaily(
                employee, record, policies.GeneralAt(record.Date), policies.DepartmentAt(record.Department, record.Date)));
            results.Add(Summarize(employee, reportDepartment, daily, policies.GeneralAt(lastRecord?.Date ?? month)));
        }

        return new MonthlyBonusReportDto(month, department, results);
    }

    public async Task<EmployeeBonusDetailDto> GetEmployeeDetailAsync(
        int employeeId,
        DateOnly month,
        CancellationToken cancellationToken = default)
    {
        month = new DateOnly(month.Year, month.Month, 1);
        var records = await production.GetByEmployeeAsync(employeeId, month.Year, month.Month, cancellationToken);
        var employee = records.FirstOrDefault()?.Employee ?? await employees.GetById(employeeId)
            ?? throw new NotFoundException("Personel bulunamadı.");
        var policies = await GetPoliciesAsync(month, cancellationToken);
        var calculatedDays = new List<DailyBonusDetailDto>();
        var dailyResults = new List<DailyBonusResult>();
        var recordsByDate = records.ToLookup(record => record.Date);

        var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(month.Year, month.Month, day);
            var entries = recordsByDate[date];
            if (!entries.Any())
            {
                calculatedDays.Add(new DailyBonusDetailDto(date));
                continue;
            }

            var policy = policies.GeneralAt(date);
            foreach (var record in entries.OrderBy(record => record.Shift))
            {
                var result = calculator.CalculateDaily(
                    employee, record, policy, policies.DepartmentAt(record.Department, date));
                dailyResults.Add(result);
                calculatedDays.Add(new DailyBonusDetailDto(
                    date, record.Shift, record.ProducedQuantity, record.DefectiveQuantity, result,
                    policy.MaxDefectRate, policy.AdaptationTargetMultiplier, record.Department));
            }
        }

        var lastRecord = records.MaxBy(record => (record.Date, record.Shift, record.Id));
        var summary = Summarize(employee, lastRecord?.Department ?? employee.Department,
            dailyResults, policies.GeneralAt(lastRecord?.Date ?? month));
        return new EmployeeBonusDetailDto(month, summary, lastRecord?.EmployeeHireDate ?? employee.HireDate, calculatedDays);
    }

    private async Task<PolicyTimeline> GetPoliciesAsync(DateOnly month, CancellationToken cancellationToken)
    {
        var lastDay = new DateOnly(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
        var general = await bonusPolicies.ListThroughAsync(lastDay, cancellationToken);
        var departments = await departmentPolicies.ListThroughAsync(lastDay, cancellationToken);

        return new PolicyTimeline(general, departments.ToLookup(policy => policy.Department));
    }

    private EmployeeBonusSummaryDto Summarize(
        Employee employee, Department department, IEnumerable<DailyBonusResult> results, BonusPolicy policy) =>
        new(employee.Id, employee.RegistrationNumber, employee.FullName, department,
            calculator.CalculateMonthly(results, policy));

    private sealed class PolicyTimeline(List<BonusPolicy> general, ILookup<Department, DepartmentBonusPolicy> departments)
    {
        public BonusPolicy GeneralAt(DateOnly date) =>
            general.FirstOrDefault(policy => policy.EffectiveFrom <= date)
            ?? throw new InvalidOperationException($"Geçerli prim politikası bulunamadı ({date:dd.MM.yyyy}).");

        public DepartmentBonusPolicy DepartmentAt(Department department, DateOnly date) =>
            departments[department].FirstOrDefault(policy => policy.EffectiveFrom <= date)
            ?? throw new InvalidOperationException($"Bölüm için prim politikası bulunamadı ({department}, {date:dd.MM.yyyy}).");
    }
}
