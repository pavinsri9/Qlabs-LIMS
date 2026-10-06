namespace Qlabs.Models.DTOs.LabLocationDto
{
    public class LabLocationResponseDto
    {
        public int LabLocationId { get; set; }
        public string LabName { get; set; } = string.Empty;
        public string? ShortCode { get; set; }
        public int ConcernId { get; set; }
        public string? ConcernName { get; set; }
        public int ConcernAddressId { get; set; }
        public string? ConcernAddress { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Fax { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
