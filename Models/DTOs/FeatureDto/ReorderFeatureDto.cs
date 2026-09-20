using System.ComponentModel.DataAnnotations;

namespace Qlabs.Models.DTOs.FeatureDto
{
    public class ReorderFeatureDto
    {
        [Required]
        public int Id { get; set; }

        public int? DisplayOrder { get; set; }
    }
}
