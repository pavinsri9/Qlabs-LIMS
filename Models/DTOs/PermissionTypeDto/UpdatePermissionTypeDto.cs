using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.PermissionTypeDto
{
    public class UpdatePermissionTypeDto
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
