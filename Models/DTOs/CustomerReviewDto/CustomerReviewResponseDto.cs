namespace Qlabs.Models.DTOs.CustomerReviewDto
{
    public class CustomerReviewResponseDto
    {
        public int CustomerReviewId { get; set; }
        public string Review { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}