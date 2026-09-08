using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.Entity;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Interface;
using FluentResults;

namespace Qlabs.Services.Implementation
{
    public class MenuRoleMapService : IMenuRoleMapService
    {
        private readonly IMenuRoleMapRepository _menuRoleMapRepository;

        public MenuRoleMapService(IMenuRoleMapRepository menuRoleMapRepository)
        {
            _menuRoleMapRepository = menuRoleMapRepository;
        }

        public async Task<Result<List<MenuRoleMapDto>>> GetByRoleIdAsync(int roleId)
        {
            try
            {
                var maps = await _menuRoleMapRepository.GetByRoleIdAsync(roleId);

                var dtoList = maps.Select(m => new MenuRoleMapDto
                {
                    Id = m.Id,
                    MenuId = m.MenuId,
                    MenuName = m.Menu?.MenuName ?? string.Empty,
                    RoleId = m.RoleId,
                    IsView = m.IsView,
                    IsRead = m.IsRead,
                    IsAdd = m.IsAdd,
                    IsEdit = m.IsEdit,
                    Delete = m.Delete,
                    IsActive = m.IsActive,
                    IsApproval = m.IsApproval,
                    IsReject = m.IsReject,
                    IsDownload = m.IsDownload,
                    IsPrint = m.IsPrint,
                    IsPerview = m.IsPerview
                }).ToList();

                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<MenuRoleMapDto>>($"Unexpected error: {ex.Message}");
            }
        }

        // Accepts one menu (list of 1) or many menus in a single call.
        // Optimized: 1 SELECT to load every existing row for this role,
        // then in-memory decide add-vs-update, then 1 SaveChanges for the
        // whole batch - instead of a SELECT+SAVE pair per menu.
        public async Task<Result> SavePermissionsAsync(int roleId, List<AssignMenuPermissionDto> permissions, int UserBioId)
        {
            try
            {
                if (permissions == null || permissions.Count == 0)
                {
                    return Result.Ok();
                }

                // One round-trip for the entire role, entities come back tracked
                // by EF's change tracker so mutating them is enough - no extra
                // UpdateAsync call needed per row.
                var existingMaps = await _menuRoleMapRepository.GetByRoleIdTrackedAsync(roleId);
                var existingByMenuId = existingMaps.ToDictionary(m => m.MenuId, m => m);

                var toInsert = new List<MenuRoleMap>();
                var seenMenuIds = new HashSet<int>();
                var now = DateTime.UtcNow;

                if (permissions != null)
                {
                    foreach (var permission in permissions)
                    {
                        // Guard against the caller sending the same MenuId twice
                        // in one request - keep the last value, don't double-insert.
                        if (!seenMenuIds.Add(permission.MenuId))
                        {
                            continue;
                        }

                        if (existingByMenuId.TryGetValue(permission.MenuId, out var existing))
                        {
                            existing.IsView = permission.IsView;
                            existing.IsRead = permission.IsRead;
                            existing.IsAdd = permission.IsAdd;
                            existing.IsEdit = permission.IsEdit;
                            existing.Delete = permission.Delete;
                            existing.IsActive = permission.IsActive;
                            existing.IsApproval = permission.IsApproval;
                            existing.IsReject = permission.IsReject;
                            existing.IsDownload = permission.IsDownload;
                            existing.IsPrint = permission.IsPrint;
                            existing.IsPerview = permission.IsPerview;
                            existing.IsDelete = false; // Undelete if soft-deleted
                            existing.UpdatedBy = UserBioId;
                            existing.UpdateDate = now;
                        }
                        else
                        {
                            toInsert.Add(new MenuRoleMap
                            {
                                RoleId = roleId,
                                MenuId = permission.MenuId,
                                IsView = permission.IsView,
                                IsRead = permission.IsRead,
                                IsAdd = permission.IsAdd,
                                IsEdit = permission.IsEdit,
                                Delete = permission.Delete,
                                IsActive = permission.IsActive,
                                IsApproval = permission.IsApproval,
                                IsReject = permission.IsReject,
                                IsDownload = permission.IsDownload,
                                IsPrint = permission.IsPrint,
                                IsPerview = permission.IsPerview,
                                CreatedBy = UserBioId,
                                CreatedDate = now
                            });
                        }
                    }
                }

                // Deactivate / Soft delete all existing maps that are not in the incoming permissions list
                foreach (var existing in existingMaps)
                {
                    if (!seenMenuIds.Contains(existing.MenuId))
                    {
                        existing.IsActive = false;
                        existing.IsDelete = true;
                        existing.UpdatedBy = UserBioId;
                        existing.UpdateDate = now;
                    }
                }

                var saveResult = await _menuRoleMapRepository.SaveBulkAsync(toInsert);
                if (saveResult.IsFailed)
                {
                    return Result.Fail(saveResult.Errors);
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error saving permissions: {ex.Message}");
            }
        }
    }
}