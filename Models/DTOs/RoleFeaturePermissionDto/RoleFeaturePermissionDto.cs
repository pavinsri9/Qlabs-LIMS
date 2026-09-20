namespace Qlabs.Models.DTOs.RoleFeaturePermissionDto
{
    public class RoleFeaturePermissionDto
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int FeatureId { get; set; }
        public int PermissionTypeId { get; set; }
        public bool IsActive { get; set; }
    }
}
