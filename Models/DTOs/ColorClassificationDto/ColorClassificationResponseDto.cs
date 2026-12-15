namespace Qlabs.Models.DTOs.ColorClassificationDto
{
    public class ColorClassificationResponseDto
    {
        public int Id { get; set; }
        public string ClassificationName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
