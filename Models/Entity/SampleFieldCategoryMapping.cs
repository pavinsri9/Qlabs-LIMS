using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class SampleFieldCategoryMapping : BaseEntity
    {
        public int Id { get; set; }

        public int SampleFieldId { get; set; }
        public virtual SampleFieldMaster? SampleField { get; set; }

        public int CategoryId { get; set; }
        public virtual TestStage? Category { get; set; }
    }
}

