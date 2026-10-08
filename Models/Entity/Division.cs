using Qlabs.Models.Common;
using Qlabs.Models.Enums;

namespace Qlabs.Models.Entity
{
    public class Division : BaseEntity
    {
        public int DivisionId { get; set; }
        public DivisionCategory Category { get; set; }
        public int BioId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
