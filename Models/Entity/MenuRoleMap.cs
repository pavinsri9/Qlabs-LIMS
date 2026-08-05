using Qlabs.API.Models.Entites;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    // Grants a Role a set of CRUD-style permissions on a single Menu row.
    // One row per (RoleId, MenuId) pair.
    public class MenuRoleMap : BaseEntity
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; } = true;
        // Navigation
        public Menu? Menu { get; set; }
        public Role? Role { get; set; }
    }
}
