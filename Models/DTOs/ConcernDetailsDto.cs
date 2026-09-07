namespace Qlabs.Models.DTOs
{
    public class ConcernDetailsDto
    {
        public int ConcernId { get; set; }
        public string ConcernName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? TypeFull { get; set; }
        public string? ShortCode { get; set; } = string.Empty;
        public string? Branch { get; set; } = string.Empty;
        public string? IsDeleted { get; set; } = string.Empty;
    }
}
