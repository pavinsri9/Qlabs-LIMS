namespace Qlabs.Models.DTOs.TestRequestDto
{
    public class TestRequestWashCareImageDto
    {
        public string ImageFileName { get; set; } = string.Empty;
        public string? WashCareGroup { get; set; }
        public string? Instruction { get; set; }
    }
}
