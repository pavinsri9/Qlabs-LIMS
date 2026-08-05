namespace Qlabs.Models.DTOs
{
    // Shape returned by GET /api/menu/my-menu for building the sidebar.
    // A parent node appears here if it has its own permission row OR
    // at least one of its Children is allowed for the role (visibility rule).
    public class MenuTreeDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public List<MenuTreeDto> Children { get; set; } = new();
    }
}
