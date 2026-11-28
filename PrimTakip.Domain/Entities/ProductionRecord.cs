
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Domain.Entities
{
    public class ProductionRecord : BaseEntity
    {
        public int EmployeeId { get; set; }
        public DateOnly Date { get; set; }
        public ShiftType Shift { get; set; }
        public int ProducedQuantity { get; set; }
        public int DefectiveQuantity { get; set; }

        public int NetQuantity => ProducedQuantity - DefectiveQuantity;
        public Employee Employee { get; set; } = null!;
    }
}
