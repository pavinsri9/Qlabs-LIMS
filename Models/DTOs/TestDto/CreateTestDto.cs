    using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.TestDto
{
    /// <summary>
    /// POST request body. DepartmentId is NOT accepted from the frontend —
    /// it is always taken from the JWT claim (CurrentDepartmentId).
    /// </summary>
    public class CreateTestDto
    {
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }

        /// <summary>
        /// Optionally assign a ReportTemplate at creation time.
        /// </summary>
        public int? ReportTemplateId { get; set; }

        /// <summary>
        /// Optional category (Physical Test = 1, Colour fastness Test = 2). Nullable.
        /// </summary>
        public TestCategory? CategoryId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
