using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.DivisionDto
{
    public class DivisionResponseDto
    {
        public int DivisionId { get; set; }
        // Backward-compatibility alias
        public int FacilityTypeId => DivisionId;

        public DivisionCategory Category { get; set; }
        public string CategoryName => Category.ToString();

        // Backward-compatibility aliases
        public string Division => Category.ToString();
        public string Facility => Category.ToString();
        public string FacilityName => Category.ToString();

        public int BioId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
