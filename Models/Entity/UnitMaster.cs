using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class UnitMaster : BaseEntity
    {
        public int PId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        
    }
}
