
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public const int MaxRegistrationNumberLength = 32;

        public string RegistrationNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public Department Department { get; set; }
        public DateOnly HireDate { get; set; }

        public ICollection<ProductionRecord> ProductionRecords { get; set; } = new List<ProductionRecord>();
    }
}
