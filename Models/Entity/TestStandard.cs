using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class TestStandard : BaseEntity
    {
        public int TestStandardId { get; set; }
        public string TestStandardName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}