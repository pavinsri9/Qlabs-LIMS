using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.RoleFeaturePermissionDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class RoleFeaturePermissionService : IRoleFeaturePermissionService
    {
        private readonly IRoleFeaturePermissionRepository _roleFeaturePermissionRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IPermissionTypeRepository _permissionTypeRepository;
        private readonly IRoleRepository _roleRepository;

        public RoleFeaturePermissionService(
            IRoleFeaturePermissionRepository roleFeaturePermissionRepository,
            IFeatureRepository featureRepository,
            IPermissionTypeRepository permissionTypeRepository,
            IRoleRepository roleRepository)
        {
            _roleFeaturePermissionRepository = roleFeaturePermissionRepository;
            _featureRepository = featureRepository;
            _permissionTypeRepository = permissionTypeRepository;
            _roleRepository = roleRepository;
        }

        public async Task<Result<List<RolePermissionMatrixDto>>> GetRolePermissionMatrixAsync(int roleId)
        {
            try
            {
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                    return Result.Fail<List<RolePermissionMatrixDto>>($"Role with ID {roleId} does not exist.");

                // Load features WITH their allowed permission types
                var allFeatures = await _featureRepository.GetAllActiveWithPermissionTypesAsync();
                var rolePermissions = await _roleFeaturePermissionRepository.GetByRoleIdAsync(roleId);

                // Group assigned permissions by FeatureId
                var permissionsByFeature = rolePermissions
                    .Where(p => p.IsActive && !p.IsDelete && p.PermissionType != null && p.PermissionType.IsActive && !p.PermissionType.IsDelete)
                    .GroupBy(p => p.FeatureId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(p => new PermissionInfoItemDto
                        {
                            PermissionTypeId = p.PermissionTypeId,
                            Code = p.PermissionType!.Code,
                            Name = p.PermissionType.Name
                        }).OrderBy(pt => pt.PermissionTypeId).ToList()
                    );

                var allFeatureIds = allFeatures.Select(f => f.Id).ToHashSet();

                // Build allowed permission types lookup from FeaturePermissionTypes join
                var allowedByFeature = allFeatures.ToDictionary(
                    f => f.Id,
                    f => f.FeaturePermissionTypes?
                        .Where(fpt => !fpt.IsDelete && fpt.PermissionType != null && fpt.PermissionType.IsActive && !fpt.PermissionType.IsDelete)
                        .Select(fpt => new PermissionInfoItemDto
                        {
                            PermissionTypeId = fpt.PermissionType!.Id,
                            Code = fpt.PermissionType.Code,
                            Name = fpt.PermissionType.Name
                        })
                        .OrderBy(pt => pt.PermissionTypeId)
                        .ToList() ?? new List<PermissionInfoItemDto>()
                );

                List<RolePermissionMatrixDto> BuildTree(int? parentId)
                {
                    var siblings = allFeatures
                        .Where(f => f.ParentFeatureId == parentId)
                        .OrderBy(f => f.DisplayOrder)
                        .ThenBy(f => f.Name);

                    var list = new List<RolePermissionMatrixDto>();
                    foreach (var f in siblings)
                    {
                        var item = new RolePermissionMatrixDto
                        {
                            FeatureId = f.Id,
                            FeatureCode = f.Code,
                            FeatureName = f.Name,
                            ParentFeatureId = f.ParentFeatureId,
                            IsMenu = f.IsMenu,
                            IsSuperParent = f.IsSuperParent,
                            AllowedPermissionTypes = allowedByFeature.TryGetValue(f.Id, out var allowed) ? allowed : new List<PermissionInfoItemDto>(),
                            Permissions = permissionsByFeature.TryGetValue(f.Id, out var perms) ? perms : new List<PermissionInfoItemDto>(),
                            ChildFeatures = BuildTree(f.Id)
                        };
                        list.Add(item);
                    }
                    return list;
                }

                // Root features: ParentFeatureId == null or parent not in active features
                var rootFeatures = allFeatures
                    .Where(f => !f.ParentFeatureId.HasValue || !allFeatureIds.Contains(f.ParentFeatureId.Value))
                    .OrderBy(f => f.DisplayOrder)
                    .ThenBy(f => f.Name);

                var matrix = new List<RolePermissionMatrixDto>();
                foreach (var f in rootFeatures)
                {
                    matrix.Add(new RolePermissionMatrixDto
                    {
                        FeatureId = f.Id,
                        FeatureCode = f.Code,
                        FeatureName = f.Name,
                        ParentFeatureId = f.ParentFeatureId,
                        IsMenu = f.IsMenu,
                        IsSuperParent = f.IsSuperParent,
                        AllowedPermissionTypes = allowedByFeature.TryGetValue(f.Id, out var allowed) ? allowed : new List<PermissionInfoItemDto>(),
                        Permissions = permissionsByFeature.TryGetValue(f.Id, out var perms) ? perms : new List<PermissionInfoItemDto>(),
                        ChildFeatures = BuildTree(f.Id)
                    });
                }

                return Result.Ok(matrix);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<RolePermissionMatrixDto>>($"Unexpected error retrieving role permission matrix: {ex.Message}");
            }
        }

        public async Task<Result> BulkAssignPermissionsAsync(
            int roleId,
            List<BulkAssignRolePermissionsDto> permissions,
            int userBioId)
        {
            try
            {
                // 1. Validate role
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                    return Result.Fail($"Role with ID {roleId} does not exist.");

                // 2. Load features with allowed permission types for validation
                var allActiveFeatures = (await _featureRepository.GetAllActiveWithPermissionTypesAsync()).ToDictionary(f => f.Id);
                var allActivePermTypes = (await _permissionTypeRepository.GetAllActiveAsync()).ToDictionary(pt => pt.Id);

                // 3. Collect and validate requested pairs (FeatureId, PermissionTypeId)
                var requestedPairs = new HashSet<(int FeatureId, int PermissionTypeId)>();
                if (permissions != null)
                {
                    foreach (var item in permissions)
                    {
                        if (item.PermissionTypeIds == null) continue;

                        // Validate feature exists
                        if (!allActiveFeatures.ContainsKey(item.FeatureId))
                            return Result.Fail($"Feature with ID {item.FeatureId} does not exist or is inactive.");

                        var feature = allActiveFeatures[item.FeatureId];

                        // Restriction: SuperParent features cannot have permissions assigned
                        if (feature.IsSuperParent && item.PermissionTypeIds.Count > 0)
                            return Result.Fail($"Feature '{feature.Name}' (ID {item.FeatureId}) is a Super Parent (group) and cannot have permissions assigned.");

                        // Build allowed permission type IDs for this feature
                        var allowedPermTypeIds = feature.FeaturePermissionTypes?
                            .Where(fpt => !fpt.IsDelete)
                            .Select(fpt => fpt.PermissionTypeId)
                            .ToHashSet() ?? new HashSet<int>();

                        foreach (var permTypeId in item.PermissionTypeIds)
                        {
                            if (!allActivePermTypes.ContainsKey(permTypeId))
                                return Result.Fail($"PermissionType with ID {permTypeId} does not exist or is inactive.");

                            // Validate permission type is allowed for this feature
                            if (allowedPermTypeIds.Count > 0 && !allowedPermTypeIds.Contains(permTypeId))
                                return Result.Fail($"PermissionType '{allActivePermTypes[permTypeId].Name}' (ID {permTypeId}) is not allowed for feature '{feature.Name}' (ID {item.FeatureId}).");

                            requestedPairs.Add((item.FeatureId, permTypeId));
                        }
                    }
                }

                // 4. Load all existing mappings for role (including soft-deleted)
                var existingMappings = await _roleFeaturePermissionRepository.GetByRoleIdTrackedAsync(roleId, includeDeleted: true);
                var existingLookup = existingMappings.ToDictionary(m => (m.FeatureId, m.PermissionTypeId));

                var now = DateTime.UtcNow;
                var toInsert = new List<RoleFeaturePermission>();
                var toUpdate = new List<RoleFeaturePermission>();

                // 5. Process requested pairs
                foreach (var pair in requestedPairs)
                {
                    if (existingLookup.TryGetValue(pair, out var existing))
                    {
                        if (existing.IsDelete || !existing.IsActive)
                        {
                            existing.IsDelete = false;
                            existing.IsActive = true;
                            existing.UpdatedBy = userBioId;
                            existing.UpdateDate = now;
                            toUpdate.Add(existing);
                        }
                    }
                    else
                    {
                        toInsert.Add(new RoleFeaturePermission
                        {
                            RoleId = roleId,
                            FeatureId = pair.FeatureId,
                            PermissionTypeId = pair.PermissionTypeId,
                            IsActive = true,
                            IsDelete = false,
                            CreatedBy = userBioId,
                            CreatedDate = now
                        });
                    }
                }

                // 6. Deactivate / soft-delete mappings that were not in the request
                foreach (var existing in existingMappings)
                {
                    if (!requestedPairs.Contains((existing.FeatureId, existing.PermissionTypeId)))
                    {
                        if (!existing.IsDelete || existing.IsActive)
                        {
                            existing.IsDelete = true;
                            existing.IsActive = false;
                            existing.UpdatedBy = userBioId;
                            existing.UpdateDate = now;
                            toUpdate.Add(existing);
                        }
                    }
                }

                // 7. Save transactionally
                var saveResult = await _roleFeaturePermissionRepository.SaveBulkTransactionalAsync(toInsert, toUpdate);
                if (saveResult.IsFailed)
                {
                    return Result.Fail(saveResult.Errors);
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error saving role permissions: {ex.Message}");
            }
        }

        public async Task<Result<RoleFeaturePermissionDto>> AssignPermissionAsync(
            int roleId,
            int featureId,
            int permissionTypeId,
            int userBioId)
        {
            try
            {
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                    return Result.Fail<RoleFeaturePermissionDto>($"Role with ID {roleId} does not exist.");

                var feature = await _featureRepository.GetByIdAsync(featureId);
                if (feature == null || !feature.IsActive)
                    return Result.Fail<RoleFeaturePermissionDto>($"Feature with ID {featureId} does not exist or is inactive.");

                // Restriction: SuperParent features cannot have permissions
                if (feature.IsSuperParent)
                    return Result.Fail<RoleFeaturePermissionDto>($"Feature '{feature.Name}' is a Super Parent (group) and cannot have permissions assigned.");

                var permType = await _permissionTypeRepository.GetByIdAsync(permissionTypeId);
                if (permType == null || !permType.IsActive)
                    return Result.Fail<RoleFeaturePermissionDto>($"PermissionType with ID {permissionTypeId} does not exist or is inactive.");

                var existing = await _roleFeaturePermissionRepository.GetAsync(roleId, featureId, permissionTypeId);
                var now = DateTime.UtcNow;

                if (existing != null)
                {
                    existing.IsDelete = false;
                    existing.IsActive = true;
                    existing.UpdatedBy = userBioId;
                    existing.UpdateDate = now;

                    var updateResult = await _roleFeaturePermissionRepository.SaveBulkTransactionalAsync(
                        new List<RoleFeaturePermission>(),
                        new List<RoleFeaturePermission> { existing });

                    if (updateResult.IsFailed)
                        return Result.Fail<RoleFeaturePermissionDto>(updateResult.Errors);

                    return Result.Ok(ToDto(existing));
                }

                var newMapping = new RoleFeaturePermission
                {
                    RoleId = roleId,
                    FeatureId = featureId,
                    PermissionTypeId = permissionTypeId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = userBioId,
                    CreatedDate = now
                };

                var addResult = await _roleFeaturePermissionRepository.AddAsync(newMapping);
                if (addResult.IsFailed)
                    return Result.Fail<RoleFeaturePermissionDto>(addResult.Errors);

                return Result.Ok(ToDto(newMapping));
            }
            catch (Exception ex)
            {
                return Result.Fail<RoleFeaturePermissionDto>($"Unexpected error assigning permission: {ex.Message}");
            }
        }

        public async Task<Result> RevokePermissionAsync(
            int roleId,
            int featureId,
            int permissionTypeId,
            int userBioId)
        {
            try
            {
                var existing = await _roleFeaturePermissionRepository.GetAsync(roleId, featureId, permissionTypeId);
                if (existing == null || existing.IsDelete)
                    return Result.Ok(); // Already revoked

                existing.IsDelete = true;
                existing.IsActive = false;
                existing.UpdatedBy = userBioId;
                existing.UpdateDate = DateTime.UtcNow;

                return await _roleFeaturePermissionRepository.SaveBulkTransactionalAsync(
                    new List<RoleFeaturePermission>(),
                    new List<RoleFeaturePermission> { existing });
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error revoking permission: {ex.Message}");
            }
        }

        public async Task<Result<List<int>>> GetActiveFeatureIdsByRoleIdAsync(int roleId)
        {
            try
            {
                var ids = await _roleFeaturePermissionRepository.GetActiveFeatureIdsByRoleIdAsync(roleId);
                return Result.Ok(ids);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<int>>($"Unexpected error retrieving active feature IDs: {ex.Message}");
            }
        }

        private static RoleFeaturePermissionDto ToDto(RoleFeaturePermission entity) => new()
        {
            Id = entity.Id,
            RoleId = entity.RoleId,
            FeatureId = entity.FeatureId,
            PermissionTypeId = entity.PermissionTypeId,
            IsActive = entity.IsActive
        };
    }
}
