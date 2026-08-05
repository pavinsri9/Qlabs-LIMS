namespace Qlabs.Models.DTOs
{
    public class MenuRoleMapDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public long RoleId { get; set; }
    }
}
