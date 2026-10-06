namespace Qlabs.Models.DTOs.SampleTypeDto
{
    public class SampleTypeResponseDto
    {
        public int SampleId { get; set; }
        public string SampleName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
