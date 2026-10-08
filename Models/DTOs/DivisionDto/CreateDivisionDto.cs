using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.DivisionDto
{
    public class CreateDivisionDto
    {
        public DivisionCategory Category { get; set; }
        
        // Backward-compatibility alias
        public DivisionCategory? Facility
        {
            get => Category;
            set { if (value.HasValue) Category = value.Value; }
        }

        public int BioId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
