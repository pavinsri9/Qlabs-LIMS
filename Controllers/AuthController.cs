using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs;
using Qlabs.Models.DTOs.AuthDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        private string GetClientIp()
        {
            string forwardedIp = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? "";
            if (!string.IsNullOrWhiteSpace(forwardedIp))
            {
                return forwardedIp.Split(',')[0].Trim();
            }
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var result = await _authService.LoginAsync(loginDTO, GetClientIp());

            if (result.IsFailed)
            {
                return Unauthorized(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Invalid userBioId or password"
                });
            }

            return Ok(result.Value);
        }

        [HttpPut("Change-password")]
        public async Task<IActionResult> changePasswordAuth([FromBody] ChangePasswordDto changePasswordDto)
        {
            bool flag = true;
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Auth,
                AuditAction.Update,
                $"User BioId {CurrentUserBioId} changed password",
                () => _authService.ChangePassordAsync(changePasswordDto, CurrentUserBioId, flag));
        
            if (result.IsFailed)
            {
                return Unauthorized(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Invalid userBioId or password"
                });
            }

            return Ok(result.Value);
        }

        [HttpPut("Reset-password")]
        public async Task<IActionResult> ChangePasswordAuth([FromBody] ChangePasswordDto changePasswordDto)
        {
            bool flag = false;
            var result = await ExecuteWithAuditAsync(
                AuditScreens.Auth,
                AuditAction.Update,
                $"User BioId {CurrentUserBioId} reset password",
                () => _authService.ChangePassordAsync(changePasswordDto, CurrentUserBioId, flag));
        
            if (result.IsFailed)
            {
                return Unauthorized(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Invalid userBioId or password"
                });
            }
            return Ok(result.Value);
        }
    }
}