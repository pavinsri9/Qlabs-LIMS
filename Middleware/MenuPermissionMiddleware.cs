using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Qlabs.API.Data;

namespace Qlabs.Middleware
{
    /// <summary>
    /// Attribute to completely bypass menu permission enforcement for a controller or action.
    /// Used for public or server-to-server endpoints (e.g. InternalAPI, user profile self-service, etc.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class BypassMenuPermissionAttribute : Attribute
    {
    }

    /// <summary>
    /// Attribute to explicitly override the target Menu ID or required permission verb for an action.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class MenuPermissionAttribute : Attribute
    {
        public int MenuId { get; }
        public string Permission { get; }

        public MenuPermissionAttribute(int menuId, string permission)
        {
            MenuId = menuId;
            Permission = permission;
        }

        public MenuPermissionAttribute(string permission)
        {
            Permission = permission;
        }
    }

    /// <summary>
    /// Centralized role-based menu permission middleware.
    /// Evaluates every incoming controller request against the Menu and MenuRoleMap database catalog.
    /// </summary>
    public class MenuPermissionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MenuPermissionMiddleware> _logger;

        private static readonly string[] BypassPaths = new[]
        {
            "/api/auth/login",
            "/api/auth/change-password",
            "/api/auth/reset-password",
            "/api/internalapi",
            "/swagger",
            "/index.html"
        };

        public MenuPermissionMiddleware(RequestDelegate next, ILogger<MenuPermissionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            var endpoint = context.GetEndpoint();

            // 1. Bypass check: AllowAnonymous or BypassMenuPermission attribute on controller / action
            if (endpoint != null)
            {
                if (endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null)
                {
                    await _next(context);
                    return;
                }

                if (endpoint.Metadata.GetMetadata<BypassMenuPermissionAttribute>() != null)
                {
                    await _next(context);
                    return;
                }
            }

            // 2. Bypass check: Path-based allowlist
            var requestPath = context.Request.Path.Value ?? string.Empty;
            if (BypassPaths.Any(p => requestPath.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            // 3. Menu and permission resolution
            var explicitAttr = endpoint?.Metadata.GetMetadata<MenuPermissionAttribute>();
            string requiredPermission = explicitAttr?.Permission ?? string.Empty;
            int explicitMenuId = explicitAttr?.MenuId ?? 0;

            var routeData = context.GetRouteData();
            var controllerName = routeData?.Values["controller"]?.ToString();

            // If no controller identified in route (e.g. static files, swagger assets), pass through
            if (string.IsNullOrWhiteSpace(controllerName) && explicitMenuId <= 0)
            {
                await _next(context);
                return;
            }

            // Resolve target Menu
            Models.Entity.Menu? menu = null;
            if (explicitMenuId > 0)
            {
                menu = await dbContext.Menus.AsNoTracking()
                    .FirstOrDefaultAsync(m => m.MenuId == explicitMenuId && !m.IsDelete && m.IsActive);
            }
            else if (!string.IsNullOrWhiteSpace(controllerName))
            {
                var normalizedController = NormalizeName(controllerName);

                // Find active menu matching ControllerName
                var allActiveMenus = await dbContext.Menus.AsNoTracking()
                    .Where(m => !m.IsDelete && m.IsActive && m.ControllerName != null && m.ControllerName != "")
                    .ToListAsync();

                menu = allActiveMenus.FirstOrDefault(m => NormalizeName(m.ControllerName!) == normalizedController);
            }

            // 4. Fail-open on "no menu configured":
            // If no Menu row matches the controller at all, let the request through unchanged so modules can be secured incrementally.
            if (menu == null)
            {
                _logger.LogDebug("MenuPermissionMiddleware: No active Menu mapping found for controller '{ControllerName}'. Passing request through (fail-open).", controllerName);
                await _next(context);
                return;
            }

            // 5. Verb to permission mapping (if not explicitly overridden by attribute)
            if (string.IsNullOrWhiteSpace(requiredPermission))
            {
                var method = context.Request.Method;
                if (HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method))
                {
                    requiredPermission = "read";
                }
                else if (HttpMethods.IsPost(method))
                {
                    requiredPermission = "create";
                }
                else if (HttpMethods.IsPut(method) || HttpMethods.IsPatch(method))
                {
                    requiredPermission = "update";
                }
                else if (HttpMethods.IsDelete(method))
                {
                    requiredPermission = "delete";
                }
                else
                {
                    requiredPermission = "read";
                }
            }

            // 6. Role resolution from JWT
            var roleClaim = context.User.FindFirst("RoleId")?.Value;
            if (string.IsNullOrWhiteSpace(roleClaim) || !int.TryParse(roleClaim, out var roleId) || roleId <= 0)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "Unauthorized: role not found on token" });
                return;
            }

            // 7. Check MenuRoleMap for (RoleId, MenuId)
            var roleMap = await dbContext.MenuRoleMaps.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RoleId == roleId && m.MenuId == menu.MenuId && m.IsActive && !m.IsDelete);

            if (roleMap == null)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "Forbidden: menu not accessible" });
                return;
            }

            bool hasPermission = requiredPermission.ToLowerInvariant() switch
            {
                "create" or "add" or "post" => roleMap.IsAdd,
                "read" or "view" or "get" => roleMap.IsRead || roleMap.IsView,
                "update" or "edit" or "put" or "patch" => roleMap.IsEdit,
                "delete" => roleMap.Delete,
                "approval" => roleMap.IsApproval,
                "reject" => roleMap.IsReject,
                "download" => roleMap.IsDownload,
                "print" => roleMap.IsPrint,
                "preview" or "perview" => roleMap.IsPerview,
                _ => roleMap.IsRead || roleMap.IsView
            };

            if (!hasPermission)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "Forbidden: insufficient permissions for this action" });
                return;
            }

            await _next(context);
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return string.Empty;
            return name
                .Replace("Controller", "", StringComparison.OrdinalIgnoreCase)
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("_", "")
                .Trim()
                .ToLowerInvariant();
        }
    }
}
