using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class JobNumberDto
    {
        [JsonPropertyName("jobId")]
        public string? JobId { get; set; }

        [JsonPropertyName("styleNo")]
        public string? StyleNo { get; set; }

        [JsonPropertyName("styleNoName")]
        public string? StyleNoName
        {
            get => StyleNo;
            set => StyleNo = value;
        }

        [JsonPropertyName("buyer")]
        public string? Buyer { get; set; }

        [JsonPropertyName("ageGroup")]
        public string? AgeGroup { get; set; }

        [JsonPropertyName("fabricType")]
        public string? FabricType { get; set; }

        [JsonPropertyName("requiredGsm")]
        public string? RequiredGsm { get; set; }

        [JsonPropertyName("fabricContent")]
        public string? FabricContent { get; set; }

        [JsonPropertyName("frabicContent")]
        public string? FrabicContent
        {
            get => FabricContent;
            set => FabricContent = value;
        }

        [JsonPropertyName("printType")]
        public string? PrintType { get; set; }

        [JsonPropertyName("printype")]
        public string? Printype
        {
            get => PrintType;
            set => PrintType = value;
        }

        [JsonPropertyName("printColor")]
        public string? PrintColor { get; set; }

        [JsonPropertyName("color")]
        [JsonConverter(typeof(SingleOrListStringConverter))]
        public List<string> Color { get; set; } = new List<string>();
    }

    public class SingleOrListStringConverter : JsonConverter<List<string>>
    {
        public override List<string> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return new List<string>();
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                var value = reader.GetString();
                return string.IsNullOrWhiteSpace(value) ? new List<string>() : new List<string> { value };
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var list = new List<string>();
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndArray)
                        return list;

                    if (reader.TokenType == JsonTokenType.String)
                    {
                        var item = reader.GetString();
                        if (!string.IsNullOrWhiteSpace(item))
                            list.Add(item);
                    }
                }
                return list;
            }

            return new List<string>();
        }

        public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
