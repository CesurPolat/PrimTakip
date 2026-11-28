using System.ComponentModel.DataAnnotations;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Presentation.Models;

public sealed class BonusPolicyFormViewModel
{
    [Display(Name = "Hata oranı sınırı (%)")]
    [Required(ErrorMessage = "Hata oranı sınırını girin.")]
    public string MaxDefectRatePercent { get; set; } = string.Empty;

    [Display(Name = "Gece vardiyası ek primi (%)")]
    [Required(ErrorMessage = "Gece vardiyası ek primini girin.")]
    public string NightShiftBonusPercent { get; set; } = string.Empty;

    [Display(Name = "Adaptasyon süresi (gün)")]
    [Required(ErrorMessage = "Adaptasyon süresini girin.")]
    [Range(0, int.MaxValue, ErrorMessage = "Adaptasyon süresi negatif olamaz.")]
    public int? AdaptationPeriodDays { get; set; }

    [Display(Name = "Adaptasyon hedef oranı (%)")]
    [Required(ErrorMessage = "Adaptasyon hedef oranını girin.")]
    public string AdaptationTargetPercent { get; set; } = string.Empty;

    [Display(Name = "Aylık prim limiti (₺)")]
    [Required(ErrorMessage = "Aylık prim limitini girin.")]
    public string MonthlyBonusLimit { get; set; } = string.Empty;
}

public sealed class DepartmentBonusFormViewModel
{
    [EnumDataType(typeof(Department), ErrorMessage = "Geçerli bir bölüm seçin.")]
    public Department Department { get; set; }

    [Required(ErrorMessage = "Bölüm hedefini girin.")]
    [Range(1, int.MaxValue, ErrorMessage = "Bölüm hedefi sıfırdan büyük olmalı.")]
    public int? Target { get; set; }

    [Required(ErrorMessage = "Birim primi girin.")]
    public string UnitBonus { get; set; } = string.Empty;
}

public sealed class DepartmentBonusSettingsViewModel
{
    public List<DepartmentBonusFormViewModel> Items { get; set; } = [];
}
