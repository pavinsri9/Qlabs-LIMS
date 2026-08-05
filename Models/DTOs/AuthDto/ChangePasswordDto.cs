using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs.AuthDto
{
    public class ChangePasswordDto
    {
        public int userId {get; set;}
        public string? Currentpassword{get; set;} = string.Empty;
        public string UpdatePassword{get; set;} = string.Empty;
        
    }
}