using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Results;
using PrimTakip.Domain.Services;
using Xunit;

namespace PrimTakip.Domain.Tests.Services;

public sealed class BonusCalculatorTests
{
    private static readonly DateOnly ProductionDate = new(2026, 11, 28);
    private readonly BonusCalculator calculator = new();
    private readonly BonusPolicy policy = new()
    {
        MaxDefectRate = 0.05m,
        NightShiftMultiplier = 1.20m,
        AdaptationPeriodDays = 30,
        AdaptationTargetMultiplier = 0.70m,
        MonthlyBonusLimit = 5000m
    };

    [Theory]
    [InlineData(Department.Sewing, ShiftType.Day, 300, 10, 290, 6000)]
    [InlineData(Department.Cutting, ShiftType.Night, 500, 20, 480, 7680)]
    [InlineData(Department.Packing, ShiftType.Day, 650, 10, 640, 1600)]
    public void CalculateDaily_AppliesDepartmentAndShiftRates(
        Department department, ShiftType shift, int produced, int defective, int expectedNet, int expectedBonusInKurus)
    {
        var result = CalculateDaily(produced, defective, department, shift);

        Assert.Equal(expectedNet, result.NetQuantity);
        Assert.Equal(expectedBonusInKurus / 100m, result.BonusAmount);
        Assert.Equal(BonusStatus.Eligible, result.Status);
    }

    [Theory]
    [InlineData(25, BonusStatus.Eligible, 6000)]
    [InlineData(26, BonusStatus.DefectRateExceeded, 0)]
    public void CalculateDaily_RejectsDefectsOnlyAboveFivePercent(
        int defective, BonusStatus expectedStatus, int expectedBonusInKurus)
    {
        var result = CalculateDaily(500, defective);

        Assert.Equal(defective / 500m, result.DefectRate);
        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(expectedBonusInKurus / 100m, result.BonusAmount);
    }

    [Theory]
    [InlineData(399, BonusStatus.BelowTarget)]
    [InlineData(400, BonusStatus.TargetMetWithoutExcess)]
    public void CalculateDaily_PaysOnlyForProductionAboveTarget(int produced, BonusStatus expectedStatus)
    {
        var result = CalculateDaily(produced);

        Assert.Equal(400m, result.Target);
        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(0m, result.BonusAmount);
    }

    [Fact]
    public void CalculateDaily_ZeroProductionHasNoDefectRateOrBonus()
    {
        var result = CalculateDaily(0);

        Assert.Equal(0, result.NetQuantity);
        Assert.Equal(0m, result.DefectRate);
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal(BonusStatus.NoProduction, result.Status);
    }

    [Theory]
    [InlineData(29, true, 280, 56)]
    [InlineData(30, false, 400, 0)]
    public void CalculateDaily_UsesReducedTargetOnlyInFirstThirtyDays(
        int daysSinceHire, bool expectedAdaptation, int expectedTarget, int expectedBonus)
    {
        var result = CalculateDaily(350, daysSinceHire: daysSinceHire);

        Assert.Equal(expectedAdaptation, result.IsAdaptationPeriod);
        Assert.Equal((decimal)expectedTarget, result.Target);
        Assert.Equal((decimal)expectedBonus, result.BonusAmount);
    }

    [Fact]
    public void CalculateDaily_RoundsMidpointToTwoDecimalPlaces()
    {
        var result = CalculateDaily(401, unitBonus: 0.805m);

        Assert.Equal(1m, result.ExcessQuantity);
        Assert.Equal(0.81m, result.BonusAmount);
    }

    [Fact]
    public void CalculateMonthly_AddsDailyResultsAndRoundsDownToWholeLira()
    {
        var day = CalculateDaily(500, 20);
        var night = CalculateDaily(500, 20, shift: ShiftType.Night);

        var result = calculator.CalculateMonthly([day, night], policy);

        Assert.Equal(960L, result.TotalNetQuantity);
        Assert.Equal(140.80m, result.RawBonus);
        Assert.Equal(140m, result.FinalBonus);
        Assert.Equal(0.80m, result.RoundingDeduction);
        Assert.False(result.IsLimitApplied);
    }

    [Fact]
    public void CalculateMonthly_CapsPayableBonusAtFiveThousandLira()
    {
        var day = CalculateDaily(3120);
        var night = CalculateDaily(3550, shift: ShiftType.Night);

        var result = calculator.CalculateMonthly([day, night], policy);

        Assert.Equal(5200m, result.RawBonus);
        Assert.Equal(5000m, result.FinalBonus);
        Assert.Equal(200m, result.LimitDeduction);
        Assert.True(result.IsLimitApplied);
    }

    [Fact]
    public void CalculateMonthly_NoProductionRecordsMeansNoPayableBonus()
    {
        var result = calculator.CalculateMonthly([], policy);

        Assert.Equal(0L, result.TotalNetQuantity);
        Assert.Equal(0m, result.FinalBonus);
    }

    [Fact]
    public void CalculateDaily_UsesProductionSnapshotAfterEmployeeChanges()
    {
        var employee = new Employee
        {
            Id = 1,
            Department = Department.Sewing,
            HireDate = ProductionDate.AddDays(-60)
        };
        var production = new ProductionRecord
        {
            EmployeeId = employee.Id,
            Department = Department.Cutting,
            EmployeeHireDate = ProductionDate.AddDays(-10),
            Date = ProductionDate,
            Shift = ShiftType.Day,
            ProducedQuantity = 500
        };
        var rule = new DepartmentBonusPolicy { Department = Department.Cutting, Target = 400, UnitBonus = 0.80m };

        var result = calculator.CalculateDaily(employee, production, policy, rule);

        Assert.True(result.IsAdaptationPeriod);
        Assert.Equal(280m, result.Target);
        Assert.Equal(176m, result.BonusAmount);
    }

    [Fact]
    public void CalculateMonthly_HandlesMaximumAcceptedBonusInputs()
    {
        policy.NightShiftMultiplier = 11m;
        var daily = CalculateDaily(int.MaxValue, shift: ShiftType.Night, unitBonus: 1_000_000m);

        var result = calculator.CalculateMonthly(Enumerable.Repeat(daily, 62), policy);

        Assert.Equal(23_622_315_717_000_000m, daily.BonusAmount);
        Assert.Equal(1_464_583_574_454_000_000m, result.RawBonus);
        Assert.Equal(5000m, result.FinalBonus);
    }

    private DailyBonusResult CalculateDaily(
        int produced, int defective = 0, Department department = Department.Cutting,
        ShiftType shift = ShiftType.Day, int daysSinceHire = 60, decimal? unitBonus = null)
    {
        var (target, rate) = department switch
        {
            Department.Cutting => (400, 0.80m),
            Department.Sewing => (250, 1.50m),
            Department.Packing => (600, 0.40m),
            _ => throw new ArgumentOutOfRangeException(nameof(department))
        };
        var employee = new Employee
        {
            Id = 1,
            RegistrationNumber = "SN-1001",
            FullName = "Örnek Personel",
            Department = department,
            HireDate = ProductionDate.AddDays(-daysSinceHire)
        };
        var record = new ProductionRecord
        {
            EmployeeId = employee.Id,
            Department = employee.Department,
            EmployeeHireDate = employee.HireDate,
            Date = ProductionDate,
            Shift = shift,
            ProducedQuantity = produced,
            DefectiveQuantity = defective
        };
        var departmentPolicy = new DepartmentBonusPolicy
        {
            Department = department,
            Target = target,
            UnitBonus = unitBonus ?? rate
        };

        return calculator.CalculateDaily(employee, record, policy, departmentPolicy);
    }
}
