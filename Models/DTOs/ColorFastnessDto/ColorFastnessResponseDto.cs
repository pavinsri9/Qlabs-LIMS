namespace Qlabs.Models.DTOs.ColorFastnessDto
{
    public class ColorFastnessResponseDto
    {
        public int ColorFastnessId { get; set; }
        public string ColorFastnessName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}