
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Exceptions;

namespace PrimTakip.Domain.Entities
{
    public class ProductionRecord : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Department Department { get; set; }
        public DateOnly EmployeeHireDate { get; set; }
        public DateOnly Date { get; set; }
        public ShiftType Shift { get; set; }
        public int ProducedQuantity { get; set; }
        public int DefectiveQuantity { get; set; }

        public int NetQuantity => ProducedQuantity - DefectiveQuantity;
        public Employee Employee { get; set; } = null!;

        public void ValidateForHireDate(DateOnly hireDate)
        {
            if (Date < hireDate)
                throw new DomainException("Üretim tarihi işe giriş tarihinden önce olamaz.");

            if (ProducedQuantity < 0)
                throw new DomainException("Üretim adedi negatif olamaz.");

            if (DefectiveQuantity < 0)
                throw new DomainException("Hatalı adet negatif olamaz.");

            if (DefectiveQuantity > ProducedQuantity)
                throw new DomainException("Hatalı adet üretim adedini aşamaz.");

            if (!Enum.IsDefined(Shift))
                throw new DomainException("Geçersiz vardiya türü.");
        }
    }
}
