namespace Qlabs.Models.DTOs.TestStandardDto
{
    public class TestStandardResponseDto
    {
        public int TestStandardId { get; set; }
        public string TestStandardName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
