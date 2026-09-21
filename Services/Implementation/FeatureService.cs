using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Models.DTOs.FeatureDto;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class FeatureService : IFeatureService
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IRoleFeaturePermissionRepository _roleFeaturePermissionRepository;
        private readonly IPermissionTypeRepository _permissionTypeRepository;
        private readonly AppDbContext _context;

        public FeatureService(
            IFeatureRepository featureRepository,
            IRoleFeaturePermissionRepository roleFeaturePermissionRepository,
            IPermissionTypeRepository permissionTypeRepository,
            AppDbContext context)
        {
            _featureRepository = featureRepository;
            _roleFeaturePermissionRepository = roleFeaturePermissionRepository;
            _permissionTypeRepository = permissionTypeRepository;
            _context = context;
        }

        public async Task<Result<FeatureDto>> CreateAsync(CreateFeatureDto dto, int userBioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Code))
                    return Result.Fail<FeatureDto>("Feature code is required.");

                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<FeatureDto>("Feature name is required.");

                var normalizedCode = dto.Code.Trim().ToUpperInvariant();

                if (await _featureRepository.ExistsCodeAsync(normalizedCode))
                    return Result.Fail<FeatureDto>($"A feature with code '{normalizedCode}' already exists.");

                // Validation: IsMenu=false requires a ParentFeatureId
                if (!dto.IsMenu && (!dto.ParentFeatureId.HasValue || dto.ParentFeatureId.Value <= 0))
                    return Result.Fail<FeatureDto>("A non-menu (child) feature must have a Parent Feature.");

                // Validation: SuperParent cannot have PermissionTypeIds
                if (dto.IsSuperParent && dto.PermissionTypeIds != null && dto.PermissionTypeIds.Count > 0)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have permission types assigned.");

                // Validation: SuperParent cannot have a ParentFeatureId
                if (dto.IsSuperParent && dto.ParentFeatureId.HasValue && dto.ParentFeatureId.Value > 0)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have a Parent Feature.");

                // Validation: SuperParent must be a menu category
                if (dto.IsSuperParent && !dto.IsMenu)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have IsMenu set to false.");

                if (dto.ParentFeatureId.HasValue && dto.ParentFeatureId.Value > 0)
                {
                    var parent = await _featureRepository.GetByIdAsync(dto.ParentFeatureId.Value);
                    if (parent == null || !parent.IsActive)
                        return Result.Fail<FeatureDto>("Parent feature does not exist or is inactive.");
                }

                // Validate permission type IDs exist
                var permissionTypeIds = dto.PermissionTypeIds?.Distinct().ToList() ?? new List<int>();
                if (permissionTypeIds.Count > 0)
                {
                    var allActivePermTypes = (await _permissionTypeRepository.GetAllActiveAsync()).ToDictionary(pt => pt.Id);
                    foreach (var ptId in permissionTypeIds)
                    {
                        if (!allActivePermTypes.ContainsKey(ptId))
                            return Result.Fail<FeatureDto>($"PermissionType with ID {ptId} does not exist or is inactive.");
                    }
                }

                // Child features (IsMenu == false) have no display order (kept as null)
                int? finalDisplayOrder = dto.IsMenu ? dto.DisplayOrder : null;

                var feature = new Feature
                {
                    Code = normalizedCode,
                    Name = dto.Name.Trim(),
                    ParentFeatureId = (dto.ParentFeatureId.HasValue && dto.ParentFeatureId.Value > 0) ? dto.ParentFeatureId.Value : null,
                    IsMenu = dto.IsMenu,
                    IsSuperParent = dto.IsSuperParent,
                    DisplayOrder = finalDisplayOrder,
                    IsActive = true,
                    CreatedBy = userBioId,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await _featureRepository.AddAsync(feature);
                if (result.IsFailed)
                    return Result.Fail<FeatureDto>(result.Errors);

                // Save FeaturePermissionType join records
                if (!dto.IsSuperParent && permissionTypeIds.Count > 0)
                {
                    var now = DateTime.UtcNow;
                    foreach (var ptId in permissionTypeIds)
                    {
                        _context.FeaturePermissionTypes.Add(new FeaturePermissionType
                        {
                            FeatureId = feature.Id,
                            PermissionTypeId = ptId,
                            CreatedBy = userBioId,
                            CreatedDate = now
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                // Reload with permission types for DTO mapping
                var loaded = await LoadFeatureWithPermissionTypesAsync(feature.Id);
                return Result.Ok(ToDto(loaded ?? feature));
            }
            catch (Exception ex)
            {
                return Result.Fail<FeatureDto>($"Unexpected error creating feature: {ex.Message}");
            }
        }

        public async Task<Result<FeatureDto>> GetByIdAsync(int id)
        {
            try
            {
                var feature = await LoadFeatureWithPermissionTypesAsync(id);
                if (feature == null)
                    return Result.Fail<FeatureDto>("Feature not found.");

                return Result.Ok(ToDto(feature));
            }
            catch (Exception ex)
            {
                return Result.Fail<FeatureDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<FeatureDto>>> GetAllAsync(FeatureFilterDto? filter = null)
        {
            try
            {
                var features = await _context.Features
                    .AsNoTracking()
                    .Include(f => f.FeaturePermissionTypes.Where(fpt => !fpt.IsDelete))
                        .ThenInclude(fpt => fpt.PermissionType)
                    .Where(f => !f.IsDelete)
                    .OrderBy(f => f.DisplayOrder.HasValue ? f.DisplayOrder.Value : int.MaxValue)
                    .ThenBy(f => f.Name)
                    .ToListAsync();

                if (filter != null)
                {
                    if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                    {
                        var term = filter.SearchTerm.Trim().ToLower();
                        features = features.Where(f => f.Name.ToLower().Contains(term) || f.Code.ToLower().Contains(term)).ToList();
                    }
                    if (filter.IsMenu.HasValue)
                        features = features.Where(f => f.IsMenu == filter.IsMenu.Value).ToList();
                    if (filter.IsActive.HasValue)
                        features = features.Where(f => f.IsActive == filter.IsActive.Value).ToList();
                }

                var dtoList = features.Select(ToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<FeatureDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<FeatureTreeDto>>> GetFeatureTreeAsync()
        {
            try
            {
                var features = await _featureRepository.GetAllActiveAsync();
                var tree = BuildHierarchy(features, null);
                return Result.Ok(tree);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<FeatureTreeDto>>($"Unexpected error retrieving feature tree: {ex.Message}");
            }
        }

        public async Task<Result<FeatureDto>> UpdateAsync(int id, UpdateFeatureDto dto, int userBioId)
        {
            try
            {
                var feature = await _featureRepository.GetByIdAsync(id);
                if (feature == null)
                    return Result.Fail<FeatureDto>("Feature not found.");

                if (string.IsNullOrWhiteSpace(dto.Code))
                    return Result.Fail<FeatureDto>("Feature code is required.");

                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Result.Fail<FeatureDto>("Feature name is required.");

                var normalizedCode = dto.Code.Trim().ToUpperInvariant();

                if (await _featureRepository.ExistsCodeAsync(normalizedCode, id))
                    return Result.Fail<FeatureDto>($"A feature with code '{normalizedCode}' already exists.");

                // Validation: IsMenu=false requires a ParentFeatureId
                if (!dto.IsMenu && (!dto.ParentFeatureId.HasValue || dto.ParentFeatureId.Value <= 0))
                    return Result.Fail<FeatureDto>("A non-menu (child) feature must have a Parent Feature.");

                // Validation: SuperParent cannot have PermissionTypeIds
                if (dto.IsSuperParent && dto.PermissionTypeIds != null && dto.PermissionTypeIds.Count > 0)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have permission types assigned.");

                // Validation: SuperParent cannot have a ParentFeatureId
                if (dto.IsSuperParent && dto.ParentFeatureId.HasValue && dto.ParentFeatureId.Value > 0)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have a Parent Feature.");

                // Validation: SuperParent must be a menu category
                if (dto.IsSuperParent && !dto.IsMenu)
                    return Result.Fail<FeatureDto>("A Super Parent (group) feature cannot have IsMenu set to false.");

                int? targetParentId = (dto.ParentFeatureId.HasValue && dto.ParentFeatureId.Value > 0) ? dto.ParentFeatureId.Value : null;

                if (targetParentId.HasValue)
                {
                    if (targetParentId.Value == id)
                        return Result.Fail<FeatureDto>("A feature cannot be its own parent.");

                    var parent = await _featureRepository.GetByIdAsync(targetParentId.Value);
                    if (parent == null || !parent.IsActive)
                        return Result.Fail<FeatureDto>("Parent feature does not exist or is inactive.");

                    // Cycle detection: check if targetParent is a descendant of this feature
                    if (await IsDescendantAsync(id, targetParentId.Value))
                        return Result.Fail<FeatureDto>("Cyclic hierarchy detected: cannot set a descendant as the parent feature.");
                }

                // Validate permission type IDs exist
                var permissionTypeIds = dto.PermissionTypeIds?.Distinct().ToList() ?? new List<int>();
                if (permissionTypeIds.Count > 0 && !dto.IsSuperParent)
                {
                    var allActivePermTypes = (await _permissionTypeRepository.GetAllActiveAsync()).ToDictionary(pt => pt.Id);
                    foreach (var ptId in permissionTypeIds)
                    {
                        if (!allActivePermTypes.ContainsKey(ptId))
                            return Result.Fail<FeatureDto>($"PermissionType with ID {ptId} does not exist or is inactive.");
                    }
                }

                feature.Code = normalizedCode;
                feature.Name = dto.Name.Trim();
                feature.ParentFeatureId = targetParentId;
                feature.IsMenu = dto.IsMenu;
                feature.IsSuperParent = dto.IsSuperParent;
                feature.DisplayOrder = dto.IsMenu ? dto.DisplayOrder : null;
                feature.IsActive = dto.IsActive;
                feature.UpdatedBy = userBioId;
                feature.UpdateDate = DateTime.UtcNow;

                var result = await _featureRepository.UpdateAsync(feature);
                if (result.IsFailed)
                    return Result.Fail<FeatureDto>(result.Errors);

                // Reconcile FeaturePermissionType join records
                await ReconcileFeaturePermissionTypesAsync(feature.Id, dto.IsSuperParent ? new List<int>() : permissionTypeIds, userBioId);

                // Reload with permission types for DTO mapping
                var loaded = await LoadFeatureWithPermissionTypesAsync(feature.Id);
                return Result.Ok(ToDto(loaded ?? feature));
            }
            catch (Exception ex)
            {
                return Result.Fail<FeatureDto>($"Unexpected error updating feature: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int id, int userBioId)
        {
            try
            {
                var feature = await _featureRepository.GetByIdAsync(id);
                if (feature == null)
                    return Result.Fail("Feature not found.");

                if (await _featureRepository.HasChildrenAsync(id))
                    return Result.Fail("Cannot delete a feature that has child features. Reassign or delete child features first.");

                feature.IsDelete = true;
                feature.IsActive = false;
                feature.UpdatedBy = userBioId;
                feature.UpdateDate = DateTime.UtcNow;

                var result = await _featureRepository.UpdateAsync(feature);
                if (result.IsFailed)
                    return Result.Fail(result.Errors);

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error deleting feature: {ex.Message}");
            }
        }

        public async Task<Result<List<FeatureTreeDto>>> GetMyMenuAsync(int roleId)
        {
            try
            {
                if (roleId <= 0)
                    return Result.Ok(new List<FeatureTreeDto>());

                var allFeatures = await _featureRepository.GetAllActiveAsync();
                var rolePermissions = await _roleFeaturePermissionRepository.GetByRoleIdAsync(roleId);

                // Find all feature IDs where the role has any active permission
                var permittedFeatureIds = rolePermissions
                    .Where(p => p.IsActive && !p.IsDelete && p.PermissionType != null && !string.IsNullOrWhiteSpace(p.PermissionType.Code))
                    .Select(p => p.FeatureId)
                    .ToHashSet();

                // Map all granted permissions by feature ID
                var permissionsByFeature = rolePermissions
                    .Where(p => p.IsActive && !p.IsDelete && p.PermissionType != null && !string.IsNullOrWhiteSpace(p.PermissionType.Code))
                    .GroupBy(p => p.FeatureId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(p => p.PermissionType!.Code.Trim().ToUpperInvariant()).Distinct().ToList()
                    );

                // Group all active features by parent ID so child features with granted permissions are included under their parents
                var byParent = allFeatures
                    .GroupBy(f => f.ParentFeatureId)
                    .ToDictionary(g => g.Key ?? 0, g => g.OrderBy(f => f.DisplayOrder.HasValue ? f.DisplayOrder.Value : int.MaxValue).ThenBy(f => f.Name).ToList());

                List<FeatureTreeDto> BuildLevel(int? parentId)
                {
                    var result = new List<FeatureTreeDto>();
                    var key = parentId ?? 0;

                    if (!byParent.TryGetValue(key, out var siblings))
                        return result;

                    foreach (var feature in siblings)
                    {
                        var children = BuildLevel(feature.Id);
                        bool hasDirectAccess = permittedFeatureIds.Contains(feature.Id);
                        bool hasChildAccess = children.Count > 0;

                        // Include feature if user has direct access or if any child is accessible
                        // SuperParent (group) features are included if any child is accessible
                        if (hasDirectAccess || hasChildAccess)
                        {
                            result.Add(new FeatureTreeDto
                            {
                                Id = feature.Id,
                                Code = feature.Code,
                                Name = feature.Name,
                                ParentFeatureId = feature.ParentFeatureId,
                                IsMenu = feature.IsMenu,
                                IsSuperParent = feature.IsSuperParent,
                                DisplayOrder = feature.DisplayOrder,
                                IsActive = feature.IsActive,
                                Permissions = permissionsByFeature.TryGetValue(feature.Id, out var perms) ? perms : new List<string>(),
                                Children = children
                            });
                        }
                    }

                    return result;
                }

                return Result.Ok(BuildLevel(null));
            }
            catch (Exception ex)
            {
                return Result.Fail<List<FeatureTreeDto>>($"Unexpected error retrieving menu: {ex.Message}");
            }
        }

        public async Task<Result> ReorderFeaturesAsync(List<ReorderFeatureDto> items, int userBioId)
        {
            try
            {
                if (items == null || items.Count == 0)
                    return Result.Ok();

                var now = DateTime.UtcNow;
                foreach (var item in items)
                {
                    var feature = await _featureRepository.GetByIdAsync(item.Id);
                    if (feature != null && !feature.IsDelete)
                    {
                        feature.DisplayOrder = item.DisplayOrder;
                        feature.UpdatedBy = userBioId;
                        feature.UpdateDate = now;
                        await _featureRepository.UpdateAsync(feature);
                    }
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error reordering features: {ex.Message}");
            }
        }

        /// <summary>
        /// Reconcile FeaturePermissionType join records for a feature.
        /// Adds new links, soft-deletes removed links, reactivates previously deleted links.
        /// </summary>
        private async Task ReconcileFeaturePermissionTypesAsync(int featureId, List<int> desiredPermTypeIds, int userBioId)
        {
            var now = DateTime.UtcNow;
            var existing = await _context.FeaturePermissionTypes
                .Where(fpt => fpt.FeatureId == featureId)
                .ToListAsync();

            var existingLookup = existing.ToDictionary(fpt => fpt.PermissionTypeId);
            var desiredSet = new HashSet<int>(desiredPermTypeIds);

            // Add or reactivate
            foreach (var ptId in desiredSet)
            {
                if (existingLookup.TryGetValue(ptId, out var existingFpt))
                {
                    if (existingFpt.IsDelete)
                    {
                        existingFpt.IsDelete = false;
                        existingFpt.UpdatedBy = userBioId;
                        existingFpt.UpdateDate = now;
                    }
                }
                else
                {
                    _context.FeaturePermissionTypes.Add(new FeaturePermissionType
                    {
                        FeatureId = featureId,
                        PermissionTypeId = ptId,
                        CreatedBy = userBioId,
                        CreatedDate = now
                    });
                }
            }

            // Soft-delete removed
            foreach (var existingFpt in existing)
            {
                if (!desiredSet.Contains(existingFpt.PermissionTypeId) && !existingFpt.IsDelete)
                {
                    existingFpt.IsDelete = true;
                    existingFpt.UpdatedBy = userBioId;
                    existingFpt.UpdateDate = now;
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task<Feature?> LoadFeatureWithPermissionTypesAsync(int id)
        {
            return await _context.Features
                .Include(f => f.FeaturePermissionTypes.Where(fpt => !fpt.IsDelete))
                    .ThenInclude(fpt => fpt.PermissionType)
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDelete);
        }

        private async Task<bool> IsDescendantAsync(int ancestorId, int potentialDescendantId)
        {
            var currentId = (int?)potentialDescendantId;
            var visited = new HashSet<int>();

            while (currentId.HasValue && visited.Add(currentId.Value))
            {
                if (currentId.Value == ancestorId)
                    return true;

                var parent = await _featureRepository.GetByIdAsync(currentId.Value);
                currentId = parent?.ParentFeatureId;
            }

            return false;
        }

        private static List<FeatureTreeDto> BuildHierarchy(List<Feature> features, int? parentId)
        {
            var result = new List<FeatureTreeDto>();
            var siblings = features
                .Where(f => f.ParentFeatureId == parentId)
                .OrderBy(f => f.DisplayOrder.HasValue ? f.DisplayOrder.Value : int.MaxValue)
                .ThenBy(f => f.Name);

            foreach (var item in siblings)
            {
                var dto = new FeatureTreeDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    ParentFeatureId = item.ParentFeatureId,
                    IsMenu = item.IsMenu,
                    IsSuperParent = item.IsSuperParent,
                    DisplayOrder = item.DisplayOrder,
                    IsActive = item.IsActive,
                    Children = BuildHierarchy(features, item.Id)
                };
                result.Add(dto);
            }

            return result;
        }

        private static FeatureDto ToDto(Feature feature) => new()
        {
            Id = feature.Id,
            Code = feature.Code,
            Name = feature.Name,
            ParentFeatureId = feature.ParentFeatureId,
            IsMenu = feature.IsMenu,
            IsSuperParent = feature.IsSuperParent,
            DisplayOrder = feature.DisplayOrder,
            IsActive = feature.IsActive,
            PermissionTypes = feature.FeaturePermissionTypes?
                .Where(fpt => !fpt.IsDelete && fpt.PermissionType != null)
                .Select(fpt => new PermissionTypeSimpleDto
                {
                    Id = fpt.PermissionType!.Id,
                    Code = fpt.PermissionType.Code,
                    Name = fpt.PermissionType.Name
                })
                .OrderBy(pt => pt.Id)
                .ToList() ?? new List<PermissionTypeSimpleDto>()
        };
    }
}
