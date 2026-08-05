using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class DepartmentDto
    {
        [JsonPropertyName("id")]
        public int DepartmentId { get; set; }

        [JsonPropertyName("deptName")]
        public string DepartmentName { get; set; } = string.Empty;

    }
}

