using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using FluentResults;

namespace Qlabs.Services.Implementation
{
    public class RoleMappingService : IRoleMappingService
    {
        private readonly IRoleMappingRepository _roleMappingRepository;
        private readonly IRoleRepository _roleRepository;

        public RoleMappingService(
            IRoleMappingRepository roleMappingRepository,
            IRoleRepository roleRepository)
        {
            _roleMappingRepository = roleMappingRepository;
            _roleRepository = roleRepository;
        }

        public async Task<Result<IEnumerable<RoleMapping>>> GetUserRoleMappingsAsync(int userId)
        {
            try
            {
                var result = await _roleMappingRepository.GetByUserIdAsync(userId);
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<RoleMapping>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<RoleMapping>> GetUserRoleAsync(int userId)
        {
            try
            {
                var result = await _roleMappingRepository.GetByUserIdFirstAsync(userId);
                if (result == null)
                    return Result.Fail<RoleMapping>("Role mapping not found");
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMapping>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<RoleMapping>> AssignRoleAsync(int userId, int roleId)
        {
            try
            {
                // Validate that the role exists
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                {
                    return Result.Fail<RoleMapping>($"Role with ID {roleId} does not exist.");
                }

                // Check if a mapping already exists for this user
                var existing = await _roleMappingRepository.GetByUserIdFirstAsync(userId);

                if (existing != null)
                {
                    // Update the existing role assignment
                    existing.RoleId     = roleId;
                    existing.UpdateDate = DateTime.UtcNow;
                    var updateResult = await _roleMappingRepository.UpdateAsync(existing);
                    if (updateResult.IsFailed)
                    {
                        return Result.Fail<RoleMapping>(updateResult.Errors);
                    }
                    return Result.Ok(updateResult.Value);
                }

                // Create a new role mapping
                var roleMapping = new RoleMapping
                {
                    UserId      = userId,
                    RoleId      = roleId,
                    CreatedDate = DateTime.UtcNow
                };

                var createResult = await _roleMappingRepository.CreateAsync(roleMapping);
                if (createResult.IsFailed)
                {
                    return Result.Fail<RoleMapping>(createResult.Errors);
                }
                return Result.Ok(createResult.Value);
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleMapping>($"Unexpected error mapping role: {ex.Message}");
            }
        }
    }
}
