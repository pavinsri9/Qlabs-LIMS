namespace Qlabs.Models.DTOs.CustomerReviewDto
{
    /// <summary>
    /// POST request body. DepartmentId is NOT accepted from frontend —
    /// it is always taken from the JWT claim (CurrentDepartmentId).
    /// </summary>
    public class CreateCustomerReviewDto
    {
        public string Review { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}