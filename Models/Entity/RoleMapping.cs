using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.API.Models.Entites;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class RoleMapping : BaseEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }

        // Navigation properties
        public Users user { get; set; }
        public Role role { get; set; }
    }
}