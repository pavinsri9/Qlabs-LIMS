using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.LabLocationDto
{
    public class CreateLabLocationDto
    {
        [Required(ErrorMessage = "Lab name is required.")]
        [StringLength(250, ErrorMessage = "Lab name cannot exceed 250 characters.")]
        public string LabName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Short code cannot exceed 50 characters.")]
        public string? ShortCode { get; set; }

        [Required(ErrorMessage = "Concern ID is required.")]
        public int ConcernId { get; set; }

        [Required(ErrorMessage = "Concern Address ID is required.")]
        public int ConcernAddressId { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Phone cannot exceed 50 characters.")]
        public string? Phone { get; set; }

        [StringLength(50, ErrorMessage = "Mobile cannot exceed 50 characters.")]
        public string? Mobile { get; set; }

        [StringLength(50, ErrorMessage = "Fax cannot exceed 50 characters.")]
        public string? Fax { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
