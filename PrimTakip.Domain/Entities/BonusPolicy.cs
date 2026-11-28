

using PrimTakip.Domain.Common;

namespace PrimTakip.Domain.Entities
{
    public class BonusPolicy : BaseEntity
    {
        public decimal MaxDefectRate { get; set; }
        public decimal NightShiftMultiplier { get; set; }
        public int AdaptationPeriodDays { get; set; }
        public decimal AdaptationTargetMultiplier { get; set; }
        public decimal MonthlyBonusLimit { get; set; }
    }
}
