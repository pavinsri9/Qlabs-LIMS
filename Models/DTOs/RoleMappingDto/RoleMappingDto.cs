namespace Qlabs.Models.DTOs
{
    public class RoleMappingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string? UserName { get; set; }
        public int? UserBioId { get; set; }
        public string? RoleName { get; set; }
    }
}
