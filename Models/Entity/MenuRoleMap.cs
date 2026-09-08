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
        public bool IsView { get; set; }
        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool Delete { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsApproval { get; set; } = false;
        public bool IsReject { get; set; } = false;
        public bool IsDownload { get; set; } = false;
        public bool IsPrint { get; set; } = false;
        public bool IsPerview { get; set; } = false;
        // Navigation
        public Menu? Menu { get; set; }
        public Role? Role { get; set; }
    }
}
