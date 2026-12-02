using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Qlabs.Models.Enums;
using Qlabs.Services.Interface;

namespace Qlabs.Controllers
{
    public class BaseController : ControllerBase
    {
        protected IAuditLogService AuditLogService =>
            HttpContext.RequestServices.GetRequiredService<IAuditLogService>();

        protected IAuditTargetResolver AuditTarget =>
            HttpContext.RequestServices.GetRequiredService<IAuditTargetResolver>();

        protected Task<Result<T>> ExecuteWithAuditAsync<T>(
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result<T>>> operation)
        {
            return AuditLogService.ExecuteWithAuditAsync(CurrentUserBioId, screen, action, description, operation);
        }

        protected Task<Result<T>> ExecuteWithAuditAsync<T>(
            string screen,
            AuditAction action,
            Func<T, string> descriptionFactory,
            Func<Task<Result<T>>> operation)
        {
            return AuditLogService.ExecuteWithAuditAsync(CurrentUserBioId, screen, action, descriptionFactory, operation);
        }

        protected Task<Result<T>> ExecuteWithAuditAsync<T>(
            string screen,
            AuditAction action,
            Func<T, Task<string>> asyncDescriptionFactory,
            Func<Task<Result<T>>> operation)
        {
            return AuditLogService.ExecuteWithAuditAsync(CurrentUserBioId, screen, action, asyncDescriptionFactory, operation);
        }

        protected Task<Result> ExecuteWithAuditAsync(
            string screen,
            AuditAction action,
            string description,
            Func<Task<Result>> operation)
        {
            return AuditLogService.ExecuteWithAuditAsync(CurrentUserBioId, screen, action, description, operation);
        }

        protected Task<Result> ExecuteWithAuditAsync(
            string screen,
            AuditAction action,
            Func<Task<string>> asyncDescriptionFactory,
            Func<Task<Result>> operation)
        {
            return AuditLogService.ExecuteWithAuditAsync(CurrentUserBioId, screen, action, asyncDescriptionFactory, operation);
        }

        protected Task<Result> LogDirectAsync(
            string screen,
            AuditAction action,
            string description)
        {
            return AuditLogService.LogDirectAsync(CurrentUserBioId, screen, action, description);
        }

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