using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class TestRequestWashCareImage : BaseEntity
    {
        public int Id { get; set; }
        public int TestRequestId { get; set; }
        public virtual TestRequest TestRequest { get; set; } = null!;
        public string ImageFileName { get; set; } = string.Empty;
    }
}
