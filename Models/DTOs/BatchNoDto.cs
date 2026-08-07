using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class BatchNoDto
    {
        [JsonPropertyName("jobNo")]
        public string? JobNo { get; set; }

        [JsonPropertyName("subJobNo")]
        public string? SubJobNo { get; set; }
    }
}
