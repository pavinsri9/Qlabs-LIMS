using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class Applicant : BaseEntity
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
