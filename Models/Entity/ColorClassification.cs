using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class ColorClassification : BaseEntity
    {
        public int Id { get; set; }
        public string ClassificationName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
