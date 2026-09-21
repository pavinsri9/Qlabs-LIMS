namespace Qlabs.Models.DTOs.ApplicantDto
{
    public class CreateApplicantDto
    {
        public string ApplicantName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
    }
}
