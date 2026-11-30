using System;
using Qlabs.Models.Enums;

namespace Qlabs.Models.Entity
{
    public class AuditLog
    {
        public long AuditLogId { get; set; }
        public int UserBioId { get; set; }
        public string Screen { get; set; } = string.Empty;
        public AuditAction Action { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
