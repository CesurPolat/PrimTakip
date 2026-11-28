using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Presentation.Models;

public sealed class ProductionFormViewModel
{
    [Display(Name = "Personel")]
    [Required(ErrorMessage = "Bir personel seçin.")]
    public int? EmployeeId { get; set; }

    [Display(Name = "Çalışılan bölüm")]
    [EnumDataType(typeof(Department), ErrorMessage = "Geçerli bir bölüm seçin.")]
    public Department? Department { get; set; }

    [Display(Name = "Üretim tarihi")]
    [Required(ErrorMessage = "Üretim tarihini girin.")]
    public DateOnly? Date { get; set; }

    [Display(Name = "Vardiya")]
    [Required(ErrorMessage = "Bir vardiya seçin.")]
    [EnumDataType(typeof(ShiftType), ErrorMessage = "Geçerli bir vardiya seçin.")]
    public ShiftType? Shift { get; set; }

    [Display(Name = "Üretilen adet")]
    [Required(ErrorMessage = "Üretilen adedi girin.")]
    [Range(0, int.MaxValue, ErrorMessage = "Üretilen adet sıfır veya daha büyük olmalı.")]
    public int? ProducedQuantity { get; set; }

    [Display(Name = "Hatalı adet")]
    [Required(ErrorMessage = "Hatalı adedi girin.")]
    [Range(0, int.MaxValue, ErrorMessage = "Hatalı adet sıfır veya daha büyük olmalı.")]
    public int? DefectiveQuantity { get; set; }

    [BindNever]
    public List<ProductionEmployeeOption> Employees { get; set; } = [];
}

public sealed class ProductionEmployeeOption(int id, string label, Department department)
{
    public int Id { get; } = id;
    public string Label { get; } = label;
    public Department Department { get; } = department;
}

public sealed class ProductionIndexViewModel(
    PagedResult<ProductionRecordDto> page,
    string search,
    DateOnly? date,
    ShiftType? shift)
{
    public PagedResult<ProductionRecordDto> Page { get; } = page;
    public List<ProductionRecordDto> Records => Page.Items;
    public string Search { get; } = search;
    public DateOnly? Date { get; } = date;
    public ShiftType? Shift { get; } = shift;
}

public static class ProductionShifts
{
    public static string Label(ShiftType shift) => shift switch
    {
        ShiftType.Day => "Gündüz",
        ShiftType.Night => "Gece",
        _ => shift.ToString()
    };

    public static List<SelectListItem> Options(ShiftType? selected = null) =>
        Enum.GetValues<ShiftType>()
            .Select(shift => new SelectListItem(Label(shift), ((int)shift).ToString(), shift == selected))
            .ToList();
}
