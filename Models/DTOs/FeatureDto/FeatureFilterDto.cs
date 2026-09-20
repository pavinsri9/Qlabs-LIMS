namespace Qlabs.Models.DTOs.FeatureDto
{
    public class FeatureFilterDto
    {
        public string? SearchTerm { get; set; }
        public bool? IsMenu { get; set; }
        public bool? IsActive { get; set; }
    }
}
