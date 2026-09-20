using System.Threading;
using System.Threading.Tasks;

namespace Qlabs.Authorization.Services
{
    public interface IPermissionChecker
    {
        Task<bool> HasPermissionAsync(
            long roleId,
            string featureCode,
            string permissionCode,
            CancellationToken cancellationToken = default);
    }
}
