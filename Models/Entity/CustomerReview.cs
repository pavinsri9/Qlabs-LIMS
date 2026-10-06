using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class CustomerReview : BaseEntity
    {
        public int CustomerReviewId{get; set;}
        public string Review {get; set;} = string.Empty;
        public bool IsActive {get; set;} = true; 
    }
}