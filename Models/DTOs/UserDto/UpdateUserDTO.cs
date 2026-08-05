using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class UpdateUserDTO
    {
        public int UserBioId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserPassword { get; set; }
        public bool Status { get; set; }
    }
}