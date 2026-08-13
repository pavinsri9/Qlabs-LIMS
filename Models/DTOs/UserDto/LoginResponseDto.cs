using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public int UserBioId { get; set; }
        public string Token { get; set; } = string.Empty;
        public List<int> MenuPermissions { get; set; } = new List<int>();
    }
}
