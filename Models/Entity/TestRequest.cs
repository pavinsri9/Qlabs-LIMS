using Qlabs.Models.Common;
using Qlabs.Models.Entity;

namespace Qlabs_Api_main.Models.Entity
{
    public class TestRequest : BaseEntity
    {
        public int IdNumber { get; set; }

        // --- I. CUSTOMER INFORMATION ---
        public string ApplicantName { get; set; }
        public DateTime Date { get; set; }
        public string Address { get; set; }
        public string PtnName { get; set; }
        public string Email { get; set; }
        public string ContactPerson { get; set; }

        public int SampleTypeId { get; set; }
        
        public virtual SampleType SampleType { get; set; }

        // --- II. Information Required On Report ---
        public string JobNo { get; set; }
        public string Brand { get; set; }
        public string Buyer { get; set; }
        public string EndUse { get; set; }
        public int Colour { get; set; }
        public string? Counts { get; set; } = string.Empty;
        public string Dia { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string BuyingOffice { get; set; } = string.Empty;
        public string Lot { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string ProdTime { get; set; }
        public string PrintType { get; set; }
        public string CareContent { get; set; }
        public string? DcNo { get; set; } = string.Empty;

        public string Others { get; set; }

        // --- NEW FIELDS ---
        public int ServiceTimeTime { get; set; }
        
        // DateOnly is available in .NET 6+ for storing just the date
        public DateOnly RequireDate { get; set; } 
        
        // TimeOnly is available in .NET 6+ for storing just the time of day
        public TimeOnly RequireTime { get; set; } 
        
        public int ReceivedUserBioId { get; set; }
        public DateTime ReceivedDate { get; set; }

        // --- MASTER DATA RELATIONSHIPS (Many-to-Many) ---
        // This allows one TestReport to have multiple WashCares, Tests, and CustomerReviews
        public virtual ICollection<WashCareInstruction> WashCares { get; set; } = new List<WashCareInstruction>();
        public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
        public virtual ICollection<CustomerReview> CustomerReviews { get; set; } = new List<CustomerReview>();   
    }
}