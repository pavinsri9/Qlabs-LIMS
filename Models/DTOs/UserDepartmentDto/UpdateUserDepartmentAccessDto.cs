using System.Collections.Generic;

namespace Qlabs.Models.DTOs.UserDepartmentDto
{
    public class UpdateUserDepartmentAccessDto
    {
        public int UserId { get; set; }
        public List<int> DepartmentIds { get; set; } = new();
    }
}
