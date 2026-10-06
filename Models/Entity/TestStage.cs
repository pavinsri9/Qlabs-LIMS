using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class TestStage : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
