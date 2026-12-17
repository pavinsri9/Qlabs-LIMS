using System;
using Qlabs.Models.Enums;

namespace Qlabs.Models.Entity
{
    public class LoginHistory
    {
        public int LoginHistoryId { get; set; }
        public int UsersId { get; set; }
        public int UserBioId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime LoginDateTime { get; set; }
        public DateTime? LogoutDateTime { get; set; }
        public LogoutType? LogoutType { get; set; }
        public string SystemIP { get; set; } = string.Empty;

        // Navigation property
        public Users? User { get; set; }
    }
}
