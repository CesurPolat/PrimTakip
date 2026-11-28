
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Domain.Entities
{
    public class DepartmentBonusPolicy : BaseEntity
    {
        public DateOnly EffectiveFrom { get; set; }
        public Department Department { get; set; }
        public int Target { get; set; }
        public decimal UnitBonus { get; set; }
    }
}
