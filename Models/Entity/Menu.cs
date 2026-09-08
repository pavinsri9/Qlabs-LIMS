using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    // Menu master: acts as the "privilege catalog" for a role.
    // Most rows are flat top-level menus (ParentId == null).
    // Today, only the User module uses a real parent/child hierarchy
    // (e.g. "User Management" as parent, "Users"/"Roles"/"Role Mapping"/"Departments" as children).
    public class Menu : BaseEntity
    {
        public int MenuId { get; set; }
        public int? ParentId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        // public Menu? Parent { get; set; }
        // public ICollection<Menu> Children { get; set; } = new List<Menu>();
    }
}
