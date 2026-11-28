using System.Reflection;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Mappings;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Application.Services.Productions;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Exceptions;
using PrimTakip.Domain.Services;
using Xunit;

namespace PrimTakip.Application.Tests.Productions;

public sealed class ProductionDepartmentTests
{
    private static readonly DateOnly ShiftDate = new(2026, 11, 27);
    private static readonly IMapper Mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<ProductionMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    private readonly Employee employee = new()
    {
        Id = 1,
        RegistrationNumber = "TEST-001",
        FullName = "Test Personel",
        Department = Department.Cutting,
        HireDate = new DateOnly(2025, 1, 1)
    };

    private readonly List<ProductionRecord> stored = [];
    private readonly ProductionService service;

    public ProductionDepartmentTests()
    {
        var employees = DependencyStub.For<IEmployeeRepository>((method, _) =>
            method.Name == nameof(IEmployeeRepository.GetById)
                ? Task.FromResult<Employee?>(employee)
                : throw new NotSupportedException(method.Name));

        var records = DependencyStub.For<IProductionRepository>((method, arguments) => method.Name switch
        {
            nameof(IProductionRepository.AddAsync) => Task.FromResult(Add((ProductionRecord)arguments[0]!)),
            nameof(IProductionRepository.GetWithEmployeeAsync) => Task.FromResult(
                stored.Find(record => record.Id == (int)arguments[0]!)),
            nameof(IProductionRepository.ExistsAsync) => Task.FromResult(Exists(arguments)),
            nameof(IProductionRepository.Update) => true,
            _ => throw new NotSupportedException(method.Name)
        });

        var unitOfWork = DependencyStub.For<IUnitOfWork>((method, arguments) => method.Name switch
        {
            nameof(IUnitOfWork.ExecuteSerializableAsync) => ((Delegate)arguments[0]!).DynamicInvoke(),
            nameof(IUnitOfWork.SaveChangesAsync) => Task.FromResult(1),
            _ => throw new NotSupportedException(method.Name)
        });

        service = new ProductionService(records, employees, unitOfWork, Mapper);
    }

    [Fact]
    public async Task Create_UsesEmployeeDepartmentWhenUnspecified()
    {
        var result = await service.CreateAsync(Request());

        Assert.Equal(Department.Cutting, result.Department);
        Assert.Equal(result.Department, Assert.Single(stored).Department);
    }

    [Theory]
    [InlineData(Department.Packing, 600, 40, 16)]
    [InlineData(Department.Sewing, 250, 150, 585)]
    public async Task Create_CalculatesBonusUsingTheSelectedShiftDepartment(
        Department department, int target, int unitBonusInKurus, int expectedBonus)
    {
        var result = await service.CreateAsync(Request(department));
        Assert.Equal(department, result.Department);
        Assert.Equal(Department.Cutting, employee.Department);

        var rules = new DepartmentBonusPolicy { Department = department, Target = target, UnitBonus = unitBonusInKurus / 100m };
        var policy = new BonusPolicy { MaxDefectRate = 0.05m };
        var bonus = new BonusCalculator().CalculateDaily(employee, Assert.Single(stored), policy, rules);

        Assert.Equal((decimal)expectedBonus, bonus.BonusAmount);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheShiftDepartmentAndKeepsItWhenUnspecified()
    {
        var created = await service.CreateAsync(Request(Department.Packing));
        var updated = await service.UpdateAsync(created.Id, Request(Department.Sewing));
        var savedAgain = await service.UpdateAsync(created.Id, Request());

        Assert.Equal(Department.Sewing, updated.Department);
        Assert.Equal(updated.Department, savedAgain.Department);
        Assert.Equal(Department.Cutting, employee.Department);
        Assert.Equal(employee.HireDate, Assert.Single(stored).EmployeeHireDate);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownDepartment()
    {
        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(Request((Department)99)));

        Assert.Empty(stored);
    }

    [Fact]
    public async Task Create_RejectsDuplicateShiftEvenWhenDepartmentDiffers()
    {
        await service.CreateAsync(Request(Department.Packing));

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(Request(Department.Sewing)));
        Assert.Single(stored);
    }

    private SaveProductionRecordDto Request(Department? department = null) =>
        new(employee.Id, ShiftDate, ShiftType.Day, 650, 10, department);

    private bool Add(ProductionRecord record)
    {
        record.Id = stored.Count + 1;
        stored.Add(record);
        return true;
    }

    private bool Exists(object?[] arguments)
    {
        var employeeId = (int)arguments[0]!;
        var date = (DateOnly)arguments[1]!;
        var shift = (ShiftType)arguments[2]!;
        int? excludedId = arguments.Length == 5 ? (int)arguments[3]! : null;

        return stored.Any(record => record.EmployeeId == employeeId
            && record.Date == date && record.Shift == shift && record.Id != excludedId);
    }
}

public class DependencyStub : DispatchProxy
{
    private Func<MethodInfo, object?[], object?> handle = null!;

    public static T For<T>(Func<MethodInfo, object?[], object?> handler) where T : class
    {
        var proxy = Create<T, DependencyStub>();
        ((DependencyStub)(object)proxy).handle = handler;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? arguments) =>
        handle(method!, arguments ?? []);
}
