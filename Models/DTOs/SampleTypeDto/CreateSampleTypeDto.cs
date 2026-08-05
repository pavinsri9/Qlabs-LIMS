namespace Qlabs.Models.DTOs.SampleTypeDto
{
    /// <summary>
    /// POST request body. DepartmentId is NOT accepted from the frontend —
    /// it is always taken from the JWT claim (CurrentDepartmentId).
    /// </summary>
    public class CreateSampleTypeDto
    {
        public string SampleName { get; set; } = string.Empty;
    }
}
