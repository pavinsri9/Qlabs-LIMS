namespace Qlabs.Models.DTOs
{
    // One row of a "save permissions for this role" request.
    public class AssignMenuPermissionDto
    {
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
    }
}