using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.FeatureDto
{
    public class UpdateFeatureDto
    {
        [Required]
        [MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int? ParentFeatureId { get; set; }

        public bool IsMenu { get; set; } = true;

        public bool IsSuperParent { get; set; } = false;

        public int? DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// IDs of permission types this feature supports.
        /// Must be empty when IsSuperParent is true.
        /// </summary>
        public List<int> PermissionTypeIds { get; set; } = new List<int>();
    }
}

