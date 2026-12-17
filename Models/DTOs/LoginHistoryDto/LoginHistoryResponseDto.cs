using System;

namespace Qlabs.Models.DTOs.LoginHistoryDto
{
    public class LoginHistoryResponseDto
    {
        public int LoginHistoryId { get; set; }
        public int UsersId { get; set; }
        public int UserBioId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime LoginDateTime { get; set; }
        public DateTime? LogoutDateTime { get; set; }
        public string? LogoutType { get; set; }
        public string SystemIP { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
    }
}
