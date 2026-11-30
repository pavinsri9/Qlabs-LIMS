using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserBioId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                var claim = user?.FindFirst("UserBioId");
                return claim != null && int.TryParse(claim.Value, out var id) ? id : 0;
            }
        }

        public string? UserName
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                return user?.FindFirst(ClaimTypes.Name)?.Value ?? user?.Identity?.Name;
            }
        }
    }
}
