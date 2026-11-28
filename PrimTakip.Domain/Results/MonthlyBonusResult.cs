

namespace PrimTakip.Domain.Results
{
    public sealed class MonthlyBonusResult
    {
        public long TotalNetQuantity { get; }
        public decimal RawBonus { get; }
        public decimal MonthlyLimit { get; }
        public decimal CappedBonus { get; }
        public decimal FinalBonus { get; }

        public MonthlyBonusResult(
            long totalNetQuantity,
            decimal rawBonus,
            decimal monthlyLimit,
            decimal cappedBonus,
            decimal finalBonus)
        {
            TotalNetQuantity = totalNetQuantity;
            RawBonus = rawBonus;
            MonthlyLimit = monthlyLimit;
            CappedBonus = cappedBonus;
            FinalBonus = finalBonus;
        }

        public decimal LimitDeduction =>
            RawBonus - CappedBonus;

        public decimal RoundingDeduction =>
            CappedBonus - FinalBonus;

        public bool IsLimitApplied =>
            RawBonus > MonthlyLimit;
    }
}
