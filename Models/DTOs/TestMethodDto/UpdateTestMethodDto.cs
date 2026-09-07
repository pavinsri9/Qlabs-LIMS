using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.TestMethodDto
{
    public class UpdateTestMethodDto
    {
        [Required(ErrorMessage = "TestStandardId is required.")]
        public int TestStandardId { get; set; }

        [Required(ErrorMessage = "TestMethodName is required.")]
        [StringLength(250, ErrorMessage = "TestMethodName cannot exceed 250 characters.")]
        public string TestMethodName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
    }
}
