namespace Qlabs.Models.DTOs.TestDto
{
    /// <summary>
    /// PUT request body. DepartmentId is never accepted or changed.
    /// </summary>
    public class UpdateTestDto
    {
        public string TestName { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}
