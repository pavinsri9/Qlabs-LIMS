namespace Qlabs.Models.DTOs.SampleTypeDto
{
    /// <summary>
    /// PUT request body. DepartmentId is never accepted or changed.
    /// </summary>
    public class UpdateSampleTypeDto
    {
        public string SampleName { get; set; } = string.Empty;
    }
}
