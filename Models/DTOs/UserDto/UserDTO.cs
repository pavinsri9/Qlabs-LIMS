using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class UserDTO
    {
        public int UserId {get; set;}
        public int UserBioId {get; set;}
        public string UserName {get; set;}
        public bool Status{get; set;}
    }
}