namespace Qlabs.Models.DTOs
{
    // One row of a "save permissions for this role" request.
    public class AssignMenuPermissionDto
    {
        public int MenuId { get; set; }
        public int RoleId { get; set; }
    }
}