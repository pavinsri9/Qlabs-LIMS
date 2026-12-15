namespace Qlabs.Models.DTOs.ColorClassificationDto
{
    public class CreateColorClassificationDto
    {
        public string ClassificationName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
