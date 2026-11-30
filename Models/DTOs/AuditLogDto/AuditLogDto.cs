using System;
using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.AuditLogDto
{
    public class AuditLogResponseDto
    {
        public long AuditLogId { get; set; }
        public int UserBioId { get; set; }
        public string? UserName { get; set; }
        public string Screen { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class AuditLogFilterDto
    {
        public int? UserBioId { get; set; }
        public string? Screen { get; set; }
        public AuditAction? Action { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? SearchTerm { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
