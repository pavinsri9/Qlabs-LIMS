namespace Qlabs.Models.DTOs.PrintTypeDto
{
    public class PrintTypeResponseDto
    {
        public int Id { get; set; }
        public string PrintTyp { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
