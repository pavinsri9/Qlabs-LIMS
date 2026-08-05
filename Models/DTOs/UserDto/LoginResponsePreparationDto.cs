using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs
{
    public class LoginResponsePreparationDto
    {
        public int UserId { get; set; }
        public int UserBioId { get; set; }
        public List<LoginDepartmentDto> Departments { get; set; } = new List<LoginDepartmentDto>();
    }
}
