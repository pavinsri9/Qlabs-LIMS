using System.Collections.Generic;

namespace Qlabs.Models.DTOs.RoleFeaturePermissionDto
{
    public class RolePermissionMatrixDto
    {
        public int FeatureId { get; set; }
        public string FeatureCode { get; set; } = string.Empty;
        public string FeatureName { get; set; } = string.Empty;
        public int? ParentFeatureId { get; set; }
        public bool IsMenu { get; set; } = true;
        public bool IsSuperParent { get; set; }

        /// <summary>
        /// Permission types this feature supports (from FeaturePermissionTypes join table).
        /// The frontend should only render checkboxes for these permission types.
        /// </summary>
        public List<PermissionInfoItemDto> AllowedPermissionTypes { get; set; } = new List<PermissionInfoItemDto>();

        /// <summary>
        /// Permission types currently assigned to the selected role for this feature.
        /// </summary>
        public List<PermissionInfoItemDto> Permissions { get; set; } = new List<PermissionInfoItemDto>();

        public List<RolePermissionMatrixDto> ChildFeatures { get; set; } = new List<RolePermissionMatrixDto>();
    }

    public class PermissionInfoItemDto
    {
        public int PermissionTypeId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}

