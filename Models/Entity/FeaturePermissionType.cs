using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    /// <summary>
    /// Join table linking a Feature to the PermissionTypes it supports.
    /// Only permission types linked here will appear as checkboxes in the role privilege matrix.
    /// </summary>
    public class FeaturePermissionType : BaseEntity
    {
        public int Id { get; set; }
        public int FeatureId { get; set; }
        public int PermissionTypeId { get; set; }

        // Navigation properties
        public Feature? Feature { get; set; }
        public PermissionType? PermissionType { get; set; }
    }
}
