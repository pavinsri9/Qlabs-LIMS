using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class Test : BaseEntity
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}