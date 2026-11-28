
using PrimTakip.Domain.Enums;

namespace PrimTakip.Domain.Results
{
    public sealed class DailyBonusResult
    {
        public int NetQuantity { get; }
        public decimal DefectRate { get; }
        public decimal Target { get; }
        public decimal ExcessQuantity { get; }
        public decimal UnitBonus { get; }
        public decimal ShiftMultiplier { get; }
        public bool IsAdaptationPeriod { get; }
        public decimal BonusAmount { get; }
        public BonusStatus Status { get; }

        public DailyBonusResult(
            int netQuantity,
            decimal defectRate,
            decimal target,
            decimal excessQuantity,
            decimal unitBonus,
            decimal shiftMultiplier,
            bool isAdaptationPeriod,
            decimal bonusAmount,
            BonusStatus status)
        {
            NetQuantity = netQuantity;
            DefectRate = defectRate;
            Target = target;
            ExcessQuantity = excessQuantity;
            UnitBonus = unitBonus;
            ShiftMultiplier = shiftMultiplier;
            IsAdaptationPeriod = isAdaptationPeriod;
            BonusAmount = bonusAmount;
            Status = status;
        }
    }
}
