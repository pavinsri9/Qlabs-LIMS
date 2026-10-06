namespace Qlabs.Models.DTOs.CustomerReviewDto
{
    /// <summary>
    /// PUT request body. DepartmentId is never accepted or changed.
    /// </summary>
    public class UpdateCustomerReviewDto
    {
        public string Review { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
