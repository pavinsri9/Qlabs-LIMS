using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class TestMethod : BaseEntity
    {
        public int TestMethodId { get; set; }
        public int TestStandardId { get; set; }
        public virtual TestStandard? TestStandard { get; set; }
        public string TestMethodName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
