using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Authorization.Attributes;
using Qlabs.Models.Common;
using Qlabs.Models.DTOs.LoginHistoryDto;
using Qlabs.Models.Enums;
using Qlabs.Services.Implementation;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LoginHistoryController : BaseController
    {
        private readonly ILoginHistoryService _loginHistoryService;
        private readonly PendingBeaconLogoutService _pendingBeaconLogoutService;

        public LoginHistoryController(
            ILoginHistoryService loginHistoryService,
            PendingBeaconLogoutService pendingBeaconLogoutService)
        {
            _loginHistoryService = loginHistoryService;
            _pendingBeaconLogoutService = pendingBeaconLogoutService;
        }

        private static int ResolveUserIdFromArgsOrToken(int? userId, string? token)
        {
            var resolvedUserId = userId ?? 0;
            if (resolvedUserId <= 0 && !string.IsNullOrWhiteSpace(token))
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var rawToken = token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                        ? token.Substring(7)
                        : token;
                    var jwt = handler.ReadJwtToken(rawToken);
                    var claim = jwt.Claims.FirstOrDefault(c => c.Type == "UserId" || c.Type == ClaimTypes.NameIdentifier);
                    if (claim != null && int.TryParse(claim.Value, out var parsedId))
                    {
                        resolvedUserId = parsedId;
                    }
                }
                catch
                {
                    // Fallback to 0 if token is invalid
                }
            }
            return resolvedUserId;
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto? dto)
        {
            _pendingBeaconLogoutService.CancelAllPendingForUser(CurrentUserId);

            var logoutType = dto?.LogoutType ?? LogoutType.Manual;
            var result = await _loginHistoryService.LogLogoutAsync(CurrentUserId, logoutType);

            if (result.IsFailed)
            {
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to record logout."
                });
            }

            return Ok(new { Message = "Logout recorded successfully." });
        }

        [HttpPost("beacon-logout")]
        [HttpGet("beacon-logout")]
        [AllowAnonymous]
        public async Task<IActionResult> BeaconLogout(
            [FromQuery] int? userId,
            [FromQuery] string? token,
            [FromQuery] string? tabId,
            [FromQuery] string? logoutType)
        {
            var resolvedUserId = ResolveUserIdFromArgsOrToken(userId, token);

            if (resolvedUserId > 0)
            {
                var type = logoutType?.Equals("SessionExpired", StringComparison.OrdinalIgnoreCase) == true
                    ? LogoutType.SessionExpired
                    : LogoutType.Manual;

                if (!string.IsNullOrWhiteSpace(tabId))
                {
                    _pendingBeaconLogoutService.ScheduleLogout(resolvedUserId, tabId, type);
                }
                else
                {
                    await _loginHistoryService.LogLogoutAsync(resolvedUserId, type);
                }
            }

            return Ok(new { Message = "Beacon logout recorded successfully." });
        }

        [HttpPost("beacon-alive")]
        [HttpGet("beacon-alive")]
        [AllowAnonymous]
        public async Task<IActionResult> BeaconAlive(
            [FromQuery] int? userId,
            [FromQuery] string? token,
            [FromQuery] string? tabId)
        {
            var resolvedUserId = UserId > 0 ? UserId : ResolveUserIdFromArgsOrToken(userId, token);

            if (resolvedUserId > 0 && !string.IsNullOrWhiteSpace(tabId))
            {
                await _pendingBeaconLogoutService.CancelOrRestoreLogoutAsync(resolvedUserId, tabId);
            }

            return Ok(new { Message = "Session alive confirmed." });
        }

        [HttpGet]
        [RequirePermission("LOGIN_HISTORY", "VIEW")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _loginHistoryService.GetAllAsync();

            if (result.IsFailed)
            {
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to retrieve login history."
                });
            }

            return Ok(result.Value);
        }

        [HttpGet("user/{usersId}")]
        [RequirePermission("LOGIN_HISTORY", "VIEW")]
        public async Task<IActionResult> GetByUserId(int usersId)
        {
            var result = await _loginHistoryService.GetByUserIdAsync(usersId);

            if (result.IsFailed)
            {
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to retrieve user login history."
                });
            }

            return Ok(result.Value);
        }

        [HttpGet("my-activity")]
        public async Task<IActionResult> GetMyActivity()
        {
            var result = await _loginHistoryService.GetByUserIdAsync(CurrentUserId);

            if (result.IsFailed)
            {
                return BadRequest(new
                {
                    Message = result.Errors.FirstOrDefault()?.Message ?? "Failed to retrieve your login history."
                });
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        [RequirePermission("LOGIN_HISTORY", "DELETE")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await ExecuteWithAuditAsync(
                AuditScreens.LoginHistory,
                AuditAction.Delete,
                $"Deleted login history record #{id}",
                () => _loginHistoryService.DeleteAsync(id));

            if (result.IsFailed)
            {
                var msg = result.Errors.FirstOrDefault()?.Message ?? "Login history record not found.";
                if (msg.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(new { Message = msg });

                return BadRequest(new { Message = msg });
            }

            return Ok(new { Message = "Login history deleted successfully." });
        }
    }
}
