namespace Qlabs.Models.DTOs.LevelDto
{
    public class LevelResponseDto
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
