using Qlabs.API.Models.Entites;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    /// <summary>
    /// Normalized RBAC mapping table.
    /// Grants a Role a specific PermissionType on a Feature.
    /// Each permission is stored as an individual row.
    /// </summary>
    public class RoleFeaturePermission : BaseEntity
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int FeatureId { get; set; }
        public int PermissionTypeId { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Role? Role { get; set; }
        public Feature? Feature { get; set; }
        public PermissionType? PermissionType { get; set; }
    }
}
