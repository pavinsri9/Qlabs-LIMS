using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.RoleFeaturePermissionDto
{
    public class BulkAssignRolePermissionsDto
    {
        [Required]
        public int FeatureId { get; set; }

        public List<int> PermissionTypeIds { get; set; } = new List<int>();
    }
}
