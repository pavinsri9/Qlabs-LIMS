using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.FacilityTypeDto
{
    public class FacilityTypeResponseDto
    {
        public int FacilityTypeId { get; set; }
        public Facility Facility { get; set; }
        public string FacilityName => Facility.ToString();
        public int BioId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
