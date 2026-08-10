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
    }
}
