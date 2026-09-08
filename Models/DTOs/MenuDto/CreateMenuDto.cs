namespace Qlabs.Models.DTOs
{
    public class CreateMenuDto
    {
        public int? ParentId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public int DisplayOrder { get; set; }
    }
}
