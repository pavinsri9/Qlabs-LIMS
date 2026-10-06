using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class RoleFilterDto
    {
        public string? RoleName { get; set; }
        public bool? IsActive { get; set; }
    }
}