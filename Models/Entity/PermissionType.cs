using System.Collections.Generic;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    /// <summary>
    /// Master data for permission actions (e.g. VIEW, CREATE, EDIT, DELETE, EXPORT, DOWNLOAD, APPROVE, REJECT, PRINT, PREVIEW).
    /// </summary>
    public class PermissionType : BaseEntity
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<RoleFeaturePermission> RoleFeaturePermissions { get; set; } = new List<RoleFeaturePermission>();
        public ICollection<FeaturePermissionType> FeaturePermissionTypes { get; set; } = new List<FeaturePermissionType>();
    }
}
