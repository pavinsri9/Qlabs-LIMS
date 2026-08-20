using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class Applicant : BaseEntity
    {
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
    }
}
