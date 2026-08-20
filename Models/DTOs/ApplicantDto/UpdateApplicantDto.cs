using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.ApplicantDto
{
    public class UpdateApplicantDto
    {
        [Required]
        public string ApplicantName { get; set; } = string.Empty;
    }
}
