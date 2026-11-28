
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Domain.Entities
{
    public class DepartmentBonusPolicy : BaseEntity
    {
        public Department Department { get; set; }
        public int Target { get; set; }
        public decimal UnitBonus { get; set; }
    }
}
