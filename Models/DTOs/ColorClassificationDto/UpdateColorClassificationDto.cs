namespace Qlabs.Models.DTOs.ColorClassificationDto
{
    public class UpdateColorClassificationDto
    {
        public string ClassificationName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
