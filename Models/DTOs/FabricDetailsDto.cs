using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class FabricDetailsDto
    {
        [JsonPropertyName("jobId")]
        public int JobId { get; set; }

        [JsonPropertyName("fabricId")]
        public int FabricId { get; set; }

        [JsonPropertyName("gsm")]
        public string? Gsm { get; set; }

        [JsonPropertyName("isType")]
        public string? IsType { get; set; }

        [JsonPropertyName("fabricFullName")]
        public string? FabricFullName { get; set; }

        [JsonPropertyName("fabricYarn")]
        public string? FabricYarn { get; set; }

        [JsonPropertyName("fabricYarnId")]
        public int FabricYarnId { get; set; }

        [JsonPropertyName("yarn")]
        public string? Yarn { get; set; }

        [JsonPropertyName("ratio")]
        public string? Ratio { get; set; }
    }
}
