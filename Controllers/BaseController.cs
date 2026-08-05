using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Qlabs.Controllers
{
    public class BaseController : ControllerBase
    {
        protected int UserId
        {
            get
            {
                var claim = User.FindFirst("UserId");
                return claim != null && int.TryParse(claim.Value, out var id) ? id : 0;
            }
        }

        protected int CurrentUserId
        {
            get
            {
                var claim = User.FindFirst("UserId");
                if (claim == null || !int.TryParse(claim.Value, out var id))
                {
                    throw new UnauthorizedAccessException("User ID is missing or invalid in JWT claims.");
                }
                return id;
            }
        }

        protected int CurrentUserBioId
        {
            get
            {
                var claim = User.FindFirst("UserBioId");
                return claim != null && int.TryParse(claim.Value, out var id) ? id : 0;
            }
        }

        protected int RoleId
        {
            get
            {
                var claim = User.FindFirst("RoleId");
                return claim != null && int.TryParse(claim.Value, out var id) ? id : 0;
            }
        }

        protected int CurrentRoleId
        {
            get
            {
                var claim = User.FindFirst("RoleId");
                if (claim == null || !int.TryParse(claim.Value, out var id))
                {
                    throw new UnauthorizedAccessException("Role ID is missing or invalid in JWT claims.");
                }
                return id;
            }
        }
    }
}