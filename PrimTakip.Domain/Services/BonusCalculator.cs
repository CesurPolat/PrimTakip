
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Exceptions;
using PrimTakip.Domain.Results;

namespace PrimTakip.Domain.Services
{
    public sealed class BonusCalculator
    {
        public DailyBonusResult CalculateDaily(
            Employee employee,
            ProductionRecord production,
            BonusPolicy bonusPolicy,
            DepartmentBonusPolicy departmentPolicy)
        {
            Validate(employee, production, departmentPolicy);

            int netQuantity = production.NetQuantity;

            decimal defectRate = production.ProducedQuantity == 0
                ? 0m
                : (decimal)production.DefectiveQuantity
                    / production.ProducedQuantity;

            int daysSinceHire = production.Date.DayNumber
                - employee.HireDate.DayNumber;

            bool isAdaptationPeriod =
                daysSinceHire < bonusPolicy.AdaptationPeriodDays;

            decimal target = departmentPolicy.Target;

            if (isAdaptationPeriod)
            {
                target *= bonusPolicy.AdaptationTargetMultiplier;
            }

            decimal shiftMultiplier = production.Shift == ShiftType.Night
                ? bonusPolicy.NightShiftMultiplier
                : 1m;

            decimal excessQuantity = Math.Max(0m, netQuantity - target);

            decimal bonusAmount = 0m;

            BonusStatus status;

            if (production.ProducedQuantity == 0)
            {
                status = BonusStatus.NoProduction;
            }
            else if (defectRate > bonusPolicy.MaxDefectRate)
            {
                status = BonusStatus.DefectRateExceeded;
            }
            else if (netQuantity < target)
            {
                status = BonusStatus.BelowTarget;
            }
            else if (netQuantity == target)
            {
                status = BonusStatus.TargetMetWithoutExcess;
            }
            else
            {
                status = BonusStatus.Eligible;

                bonusAmount = excessQuantity
                    * departmentPolicy.UnitBonus
                    * shiftMultiplier;

                bonusAmount = Math.Round(
                    bonusAmount,
                    2,
                    MidpointRounding.AwayFromZero);
            }

            return new DailyBonusResult(
                netQuantity,
                defectRate,
                target,
                excessQuantity,
                departmentPolicy.UnitBonus,
                shiftMultiplier,
                isAdaptationPeriod,
                bonusAmount,
                status);
        }

        public MonthlyBonusResult CalculateMonthly(
            IEnumerable<DailyBonusResult> dailyResults,
            BonusPolicy bonusPolicy)
        {
            var results = dailyResults.ToList();

            long totalNetQuantity = results.Sum(
                x => (long)x.NetQuantity);

            decimal rawBonus = results.Sum(
                x => x.BonusAmount);

            decimal cappedBonus = Math.Min(
                rawBonus,
                bonusPolicy.MonthlyBonusLimit);

            decimal finalBonus = Math.Floor(cappedBonus);

            return new MonthlyBonusResult(
                totalNetQuantity,
                rawBonus,
                bonusPolicy.MonthlyBonusLimit,
                cappedBonus,
                finalBonus);
        }

        private static void Validate(
            Employee employee,
            ProductionRecord production,
            DepartmentBonusPolicy departmentPolicy)
        {
            if (production.EmployeeId != employee.Id)
                throw new DomainException(
                    "Üretim kaydı personele ait değil.");

            if (employee.Department != departmentPolicy.Department)
                throw new DomainException(
                    "Personel ve bölüm politikası uyuşmuyor.");

            if (production.Date < employee.HireDate)
                throw new DomainException(
                    "Üretim tarihi işe giriş tarihinden önce olamaz.");

            if (production.ProducedQuantity < 0)
                throw new DomainException(
                    "Üretim adedi negatif olamaz.");

            if (production.DefectiveQuantity < 0)
                throw new DomainException(
                    "Hatalı adet negatif olamaz.");

            if (production.DefectiveQuantity > production.ProducedQuantity)
                throw new DomainException(
                    "Hatalı adet üretim adedini aşamaz.");

            if (!Enum.IsDefined(production.Shift))
                throw new DomainException(
                    "Geçersiz vardiya türü.");
        }
    }
}
