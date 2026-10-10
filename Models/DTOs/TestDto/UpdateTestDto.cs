using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.TestDto
{
    /// <summary>
    /// PUT request body. DepartmentId is never accepted or changed.
    /// </summary>
    public class UpdateTestDto
    {
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }

        /// <summary>
        /// Set to a valid ReportTemplate ID to map/change the template,
        /// or null to clear the mapping.
        /// </summary>
        public int? ReportTemplateId { get; set; }

        /// <summary>
        /// Optional category (Physical Test = 1, Colour fastness Test = 2). Nullable.
        /// </summary>
        public TestCategory? CategoryId { get; set; }

        public bool? IsActive { get; set; }
    }
}
