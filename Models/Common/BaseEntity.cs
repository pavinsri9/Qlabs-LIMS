namespace Qlabs.Models.Common
{
    public abstract class BaseEntity
    {
        public bool IsDelete {get; set;} = false;
        public int CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}