
using PrimTakip.Domain.Common;
using PrimTakip.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace PrimTakip.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public const int MaxRegistrationNumberLength = 450;

        public string RegistrationNumber { get; set; }
        public string FullName { get; set; }
        public Department Department { get; set; }
        public DateOnly HireDate { get; set; }

        public ICollection<ProductionRecord> ProductionRecords { get; set; } = new List<ProductionRecord>();
    }
}
