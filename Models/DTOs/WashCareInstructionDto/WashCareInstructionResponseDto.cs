namespace Qlabs.Models.DTOs.WashCareInstructionDto
{
    public class WashCareInstructionResponseDto
    {
        public int WashCareInstructionId { get; set; }
        public int GroupId { get; set; }
        public string WashCareInstructionName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
