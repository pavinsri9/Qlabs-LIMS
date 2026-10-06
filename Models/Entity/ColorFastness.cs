using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class ColorFastness : BaseEntity
    {
        public int ColorFastnessId { get; set; }
        public string ColorFastnessName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}