using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class Users : BaseEntity 
    {
        public int UsersId{get; set;}
        public int UserBioId{get; set;}
        public string UserName{get; set;} = string.Empty;
        public string UserPassword{get; set;} = string.Empty;
        public string? ApplicantName { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public int? ContactNumber { get; set;} 
        public bool Status {get; set;}
    }
}