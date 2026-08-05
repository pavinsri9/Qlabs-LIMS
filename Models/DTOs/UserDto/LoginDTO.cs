using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class LoginDTO
    {
        public int UserBioId { get; set; }
        public string UserPassword { get; set; } = string.Empty;
    }
}
