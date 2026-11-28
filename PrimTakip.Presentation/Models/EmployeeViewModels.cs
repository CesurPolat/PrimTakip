using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrimTakip.Presentation.Controllers;
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Presentation.Models;

public sealed class EmployeeFormViewModel
{
    [BindNever]
    public int? EmployeeId { get; set; }

    [Display(Name = "Sicil no")]
    [Required(ErrorMessage = "Sicil numarasını girin.")]
    [Remote(nameof(EmployeesController.CheckRegistrationNumber), "Employees", AdditionalFields = nameof(EmployeeId),
        ErrorMessage = "Bu sicil numarası zaten kullanılıyor.")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Display(Name = "Ad soyad")]
    [Required(ErrorMessage = "Ad ve soyadı girin.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Bölüm")]
    [Required(ErrorMessage = "Bir bölüm seçin.")]
    [EnumDataType(typeof(Department), ErrorMessage = "Geçerli bir bölüm seçin.")]
    public Department? Department { get; set; }

    [Display(Name = "İşe giriş tarihi")]
    [Required(ErrorMessage = "İşe giriş tarihini girin.")]
    [DataType(DataType.Date)]
    public DateOnly? HireDate { get; set; }
}

public sealed class EmployeeListItem
{
    public int Id { get; }
    public string RegistrationNumber { get; }
    public string FullName { get; }
    public Department Department { get; }
    public DateOnly HireDate { get; }

    public EmployeeListItem(
        int id,
        string registrationNumber,
        string fullName,
        Department department,
        DateOnly hireDate)
    {
        Id = id;
        RegistrationNumber = registrationNumber;
        FullName = fullName;
        Department = department;
        HireDate = hireDate;
    }

    public string Initials => string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Take(2).Select(word => char.ToUpper(word[0], CultureInfo.GetCultureInfo("tr-TR"))));
}

public sealed class EmployeeIndexViewModel
{
    public PagedResult<EmployeeListItem> Page { get; }
    public List<EmployeeListItem> Employees => Page.Items;
    public int TotalCount { get; }
    public string Search { get; }
    public Department? Department { get; }

    public EmployeeIndexViewModel(
        PagedResult<EmployeeListItem> page,
        int totalCount,
        string search,
        Department? department)
    {
        Page = page;
        TotalCount = totalCount;
        Search = search;
        Department = department;
    }
}

public static class EmployeeDepartments
{
    public static string Label(Department department) => department switch
    {
        Department.Cutting => "Kesim",
        Department.Sewing => "Dikim",
        Department.Packing => "Paketleme",
        _ => department.ToString()
    };

    public static IEnumerable<SelectListItem> Options() => Enum.GetValues<Department>()
        .Select(department => new SelectListItem(Label(department), ((int)department).ToString()));
}
