using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.Entity;
using FluentResults;

namespace Qlabs.Repositories.Interface
{
    public interface IUserDepartmentRepository
    {
        Task<IReadOnlyList<UserDepartment>> GetByUserIdAsync(int userId);
        Task<Result> AddRangeAsync(IEnumerable<UserDepartment> userDepartments);
        Task<Result> RemoveRangeAsync(IEnumerable<UserDepartment> userDepartments);
        Task<bool> VerifyUserIdandDepartmentAsync(int userId, int departmentId);
        Task<Result> SyncUserDepartmentsAsync(int userId, IEnumerable<int> incomingDepartmentIds, int userBioId);

        // Task<Result> UpdateUserDepartmentAsync();
    }
}
