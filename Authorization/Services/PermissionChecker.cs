using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;

namespace Qlabs.Authorization.Services
{
    public class PermissionChecker : IPermissionChecker
    {
        private readonly AppDbContext _context;

        public PermissionChecker(AppDbContext context) 
        {
            _context = context;
        }

        public async Task<bool> HasPermissionAsync(
            long roleId,
            string featureCode,
            string permissionCode,
            CancellationToken cancellationToken = default)
        {
            if (roleId <= 0 || string.IsNullOrWhiteSpace(featureCode) || string.IsNullOrWhiteSpace(permissionCode))
            {
                return false;
            }

            var normalizedFeatureCode = featureCode.Trim().ToUpperInvariant();
            var normalizedPermissionCode = permissionCode.Trim().ToUpperInvariant();
            var roleIdInt = (int)roleId;

            var spaceFeatureCode = normalizedFeatureCode.Replace("_", " ");
            var underscoreFeatureCode = normalizedFeatureCode.Replace(" ", "_");

            return await _context.RoleFeaturePermissions.AsNoTracking()
                .Where(rfp => rfp.RoleId == roleIdInt && rfp.IsActive && !rfp.IsDelete)
                .Where(rfp => rfp.Feature != null && 
                    (rfp.Feature.Code == normalizedFeatureCode || rfp.Feature.Code == spaceFeatureCode || rfp.Feature.Code == underscoreFeatureCode) && 
                    rfp.Feature.IsActive && !rfp.Feature.IsDelete)
                .Where(rfp => rfp.PermissionType != null && rfp.PermissionType.Code == normalizedPermissionCode && rfp.PermissionType.IsActive && !rfp.PermissionType.IsDelete)
                .AnyAsync(cancellationToken);
        }
    }
}
