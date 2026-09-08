namespace Qlabs.Models.DTOs
{
    public class MenuRoleMapDto
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public long RoleId { get; set; }
        public bool IsView { get; set; }
        public bool IsRead { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool Delete { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproval { get; set; }
        public bool IsReject { get; set; }
        public bool IsDownload { get; set; }
        public bool IsPrint { get; set; }
        public bool IsPerview { get; set; }
    }
}
