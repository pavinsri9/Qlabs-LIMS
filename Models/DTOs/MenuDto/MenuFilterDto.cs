namespace Qlabs.Models.DTOs
{
    public class MenuFilterDto
    {
        public string? MenuName { get; set; }
        public int? ParentId { get; set; }
        public bool? IsActive { get; set; }
    }
}
