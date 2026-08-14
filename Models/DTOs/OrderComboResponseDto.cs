using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class ComboDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class OrderSheetJobDetailDto
    {
        [JsonPropertyName("jobId")]
        public int JobId { get; set; }

        [JsonPropertyName("jobNoId")]
        public int JobNoId { get; set; }

        [JsonPropertyName("fabricId")]
        public int FabricId { get; set; }

        [JsonPropertyName("jobNo")]
        public string? JobNo { get; set; }

        [JsonPropertyName("orderNo")]
        public string? OrderNo { get; set; }

        [JsonPropertyName("styleNo")]
        public string? StyleNo { get; set; }

        [JsonPropertyName("buyerId")]
        public int BuyerId { get; set; }

        [JsonPropertyName("buyer")]
        public string? Buyer { get; set; }

        [JsonPropertyName("ageGroupId")]
        public int AgeGroupId { get; set; }

        [JsonPropertyName("ageGroup")]
        public string? AgeGroup { get; set; }
    }

    public class OrderComboResponseDto
    {
        [JsonPropertyName("combos")]
        public List<ComboDto> Combos { get; set; } = new List<ComboDto>();

        [JsonPropertyName("jobDetails")]
        public List<OrderSheetJobDetailDto> JobDetails { get; set; } = new List<OrderSheetJobDetailDto>();
    }
}
