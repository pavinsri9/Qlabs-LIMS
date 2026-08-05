using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class UserDepartment : BaseEntity
    {
        public int Id {get; set;}
        public int UserId {get; set;}
        public int DepartmentId {get; set;}
        public Users users{get; set;}

    }
}