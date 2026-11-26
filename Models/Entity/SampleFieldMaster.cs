using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Qlabs.Models.Enums;

namespace Qlabs.Models.Entity
{
    public class SampleFieldMaster : BaseEntity
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FieldName { get; set; } = string.Empty;

        public SampleFieldType Type { get; set; } = SampleFieldType.CustomField;

        [MaxLength(100)]
        public string? ApiFieldKey { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsEditable { get; set; } = true;

        public virtual ICollection<SampleFieldCategoryMapping> CategoryMappings { get; set; } = new List<SampleFieldCategoryMapping>();
    }
}

