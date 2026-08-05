using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.DTOs.UserDto
{
    public class UpdateUserDepartmentDto
    {
        public int UserId {get; set;}
        public int department{get; set;}  
    }
}