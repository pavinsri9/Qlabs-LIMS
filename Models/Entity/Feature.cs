using System.Collections.Generic;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    /// <summary>
    /// Represents a business/UI capability or module.
    /// Hierarchy is maintained via ParentFeatureId (null for root features).
    /// </summary>
    public class Feature : BaseEntity
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? ParentFeatureId { get; set; }
        public bool IsMenu { get; set; } = true;
        public bool IsSuperParent { get; set; } = false;
        public int? DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Feature? ParentFeature { get; set; }
        public ICollection<Feature> ChildFeatures { get; set; } = new List<Feature>();
        public ICollection<RoleFeaturePermission> RoleFeaturePermissions { get; set; } = new List<RoleFeaturePermission>();
        public ICollection<FeaturePermissionType> FeaturePermissionTypes { get; set; } = new List<FeaturePermissionType>();
    }
}
