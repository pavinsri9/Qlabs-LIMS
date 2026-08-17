using System.Text.Json.Serialization;

namespace Qlabs.Models.DTOs
{
    public class UserDetailsDto
    {
        
        [JsonPropertyName("BioId")]
        public int BioId { get; set; }

        [JsonPropertyName("EmpName")]
        public string EmpName { get; set; } = string.Empty;

        /// <summary>
        /// "N" = Active employee, "Y" = Inactive/resigned employee
        /// </summary>
        [JsonPropertyName("EmpStatus")]
        public string EmpStatus { get; set; } = string.Empty;
    }
}