using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class PrintType : BaseEntity
    {
        public int Id { get; set; }
        public string PrintTyp { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
