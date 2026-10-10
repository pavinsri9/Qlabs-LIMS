namespace Qlabs.Models.DTOs.TestDto
{
    public class TestResponseDto
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public int? ReportTemplateId { get; set; }
        public string? ReportTemplateName { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
