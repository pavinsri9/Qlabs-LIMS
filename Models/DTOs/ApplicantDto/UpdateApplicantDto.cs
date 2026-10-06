using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.ApplicantDto
{
    public class UpdateApplicantDto
    {
        [Required]
        public string ApplicantName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public bool? IsActive { get; set; }
    }
}
