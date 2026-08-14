using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class OrderSheetJobNoDto
    {
        [JsonPropertyName("jobNoId")]
        public int JobNoId { get; set; }

        [JsonPropertyName("jobId")]
        public int JobId { get; set; }

        [JsonPropertyName("jobNo")]
        public string? JobNo { get; set; }
    }
}
