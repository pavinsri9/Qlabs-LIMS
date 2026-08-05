using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.API.Data;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Qlabs.Repositories.Implementation
{
    public class UserDepartmentRepository : IUserDepartmentRepository
    {
        private readonly AppDbContext _context;

        public UserDepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<UserDepartment>> GetByUserIdAsync(int userId)
        {
            return await _context.UserDepartments
                .Where(ud => ud.UserId == userId && !ud.IsDelete)
                .ToListAsync();
        }

        public async Task<bool> VerifyUserIdandDepartmentAsync(int userId, int departmentId)
        {
            var result = await _context.UserDepartments
                .FirstOrDefaultAsync(ud =>
                    ud.UserId == userId &&
                    ud.DepartmentId == departmentId &&
                    !ud.IsDelete);

            if (result != null)
                return true;

            return false;
        }

        public async Task<Result> AddRangeAsync(IEnumerable<UserDepartment> userDepartments)
        {
            try
            {
                _context.UserDepartments.AddRange(userDepartments);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while adding user departments: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while adding user departments: {ex.Message}");
            }
        }

        public async Task<Result> RemoveRangeAsync(IEnumerable<UserDepartment> userDepartments)
        {
            try
            {
                foreach (var ud in userDepartments)
                {
                    ud.IsDelete = true;
                    ud.UpdateDate = DateTime.UtcNow;
                }

                _context.UserDepartments.UpdateRange(userDepartments);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while removing user departments: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while removing user departments: {ex.Message}");
            }
        }

        public async Task<Result> SyncUserDepartmentsAsync(int userId, IEnumerable<int> incomingDepartmentIds, int userBioId)
        {
            try
            {
                // Fetch all mappings for this user, including soft-deleted ones
                var existing = await _context.UserDepartments
                    .Where(ud => ud.UserId == userId)
                    .ToListAsync();

                var incomingSet = incomingDepartmentIds.ToHashSet();

                var toAdd = new List<UserDepartment>();
                var toUpdate = new List<UserDepartment>();

                // Process existing records in DB
                foreach (var record in existing)
                {
                    if (incomingSet.Contains(record.DepartmentId))
                    {
                        // Incoming list contains this department
                        if (record.IsDelete)
                        {
                            // It was soft-deleted, reactivate it
                            record.IsDelete = false;
                            record.UpdatedBy = userBioId;
                            record.UpdateDate = DateTime.UtcNow;
                            toUpdate.Add(record);
                        }
                        // If it's already active, we keep it as-is (do nothing)
                    }
                    else
                    {
                        // Incoming list does not contain this department
                        if (!record.IsDelete)
                        {
                            // It's active, soft-delete it
                            record.IsDelete = true;
                            record.UpdatedBy = userBioId;
                            record.UpdateDate = DateTime.UtcNow;
                            toUpdate.Add(record);
                        }
                        // If it's already soft-deleted, we do nothing
                    }
                }

                // Find incoming department IDs that do not exist at all in existing list
                var existingDepts = existing.Select(e => e.DepartmentId).ToHashSet();
                foreach (var deptId in incomingSet)
                {
                    if (!existingDepts.Contains(deptId))
                    {
                        toAdd.Add(new UserDepartment
                        {
                            UserId = userId,
                            DepartmentId = deptId,
                            CreatedBy = userBioId,
                            CreatedDate = DateTime.UtcNow,
                            IsDelete = false
                        });
                    }
                }

                if (toAdd.Any())
                {
                    _context.UserDepartments.AddRange(toAdd);
                }

                if (toUpdate.Any())
                {
                    _context.UserDepartments.UpdateRange(toUpdate);
                }

                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail($"Database error while synchronizing user departments: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error while synchronizing user departments: {ex.Message}");
            }
        }
    }
}
