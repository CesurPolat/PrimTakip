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
        var policy = await GetPolicyAsync(cancellationToken);
        var activeEmployees = await employees.ListAsync(null, department, cancellationToken);
        var records = await production.GetByMonthAsync(month.Year, month.Month, department, cancellationToken);
        var departmentRules = (await departmentPolicies.ListAsync(cancellationToken))
            .ToDictionary(rule => rule.Department);
        var recordsByEmployee = records.ToLookup(record => record.EmployeeId);

        var reportedEmployees = activeEmployees.Concat(records.Select(record => record.Employee))
            .DistinctBy(employee => employee.Id)
            .OrderBy(employee => employee.FullName)
            .ThenBy(employee => employee.Id);
        var results = new List<EmployeeBonusSummaryDto>();

        foreach (var employee in reportedEmployees)
        {
            var work = recordsByEmployee[employee.Id];
            if (!work.Any())
            {
                results.Add(Summarize(employee, [], policy));
                continue;
            }

            if (!departmentRules.TryGetValue(employee.Department, out var rule))
                throw MissingDepartmentPolicy(employee.Department);

            var daily = work.Select(record => calculator.CalculateDaily(employee, record, policy, rule));
            results.Add(Summarize(employee, daily, policy));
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
        var policy = await GetPolicyAsync(cancellationToken);
        var calculatedDays = new List<DailyBonusDetailDto>();
        var dailyResults = new List<DailyBonusResult>();
        var recordsByDate = records.ToLookup(record => record.Date);
        var rule = records.Count == 0 ? null :
            await departmentPolicies.GetByDepartmentAsync(employee.Department, cancellationToken)
                ?? throw MissingDepartmentPolicy(employee.Department);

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

            foreach (var record in entries.OrderBy(record => record.Shift))
            {
                var result = calculator.CalculateDaily(employee, record, policy, rule!);
                dailyResults.Add(result);
                calculatedDays.Add(new DailyBonusDetailDto(
                    date, record.Shift, record.ProducedQuantity, record.DefectiveQuantity, result));
            }
        }

        return new EmployeeBonusDetailDto(
            month, Summarize(employee, dailyResults, policy), policy.MaxDefectRate, calculatedDays);
    }

    private async Task<BonusPolicy> GetPolicyAsync(CancellationToken cancellationToken) =>
        await bonusPolicies.GetActivePolicyAsync(cancellationToken)
        ?? throw new InvalidOperationException("Aktif prim politikası bulunamadı.");

    private EmployeeBonusSummaryDto Summarize(
        Employee employee, IEnumerable<DailyBonusResult> results, BonusPolicy policy) =>
        new(employee.Id, employee.RegistrationNumber, employee.FullName, employee.Department,
            calculator.CalculateMonthly(results, policy));

    private static InvalidOperationException MissingDepartmentPolicy(Department department) =>
        new($"Bölüm için prim politikası bulunamadı ({department}).");
}
