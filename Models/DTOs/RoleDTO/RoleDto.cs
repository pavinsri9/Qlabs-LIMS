using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class RoleDto
    {
        // public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
