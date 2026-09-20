using System.Collections.Generic;

namespace Qlabs.Models.DTOs.FeatureDto
{
    public class FeatureDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? ParentFeatureId { get; set; }
        public bool IsMenu { get; set; }
        public bool IsSuperParent { get; set; }
        public int? DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public List<PermissionTypeSimpleDto> PermissionTypes { get; set; } = new List<PermissionTypeSimpleDto>();
    }
}

