namespace Qlabs.Models.DTOs.TestMethodDto
{
    public class TestMethodResponseDto
    {
        public int TestMethodId { get; set; }
        public int TestStandardId { get; set; }
        public string? TestStandardName { get; set; }
        public string TestMethodName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
