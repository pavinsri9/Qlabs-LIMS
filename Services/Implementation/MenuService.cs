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
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMenuRoleMapRepository _menuRoleMapRepository;

        public MenuService(IMenuRepository menuRepository, IMenuRoleMapRepository menuRoleMapRepository)
        {
            _menuRepository = menuRepository;
            _menuRoleMapRepository = menuRoleMapRepository;
        }

        public async Task<Result<MenuDto>> CreateAsync(CreateMenuDto dto, int UserBioId)
        {
            try
            {
                // if (dto.ParentId.HasValue)
                // {
                //     var parent = await _menuRepository.GetByIdAsync(dto.ParentId.Value);
                //     if (parent == null)
                //         return Result.Fail<MenuDto>("Parent menu does not exist.");
                // }
  
                var menu = new Menu
                {
                    ParentId = dto.ParentId,
                    MenuName = dto.MenuName,
                    ControllerName = dto.ControllerName,
                    DisplayOrder = dto.DisplayOrder,
                    IsActive = true,
                    CreatedBy = UserBioId,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await _menuRepository.AddAsync(menu);
                if (result.IsFailed)
                {
                    return Result.Fail<MenuDto>(result.Errors);
                }

                return Result.Ok(ToDto(menu));
            }
            catch (Exception ex)
            {
                return Result.Fail<MenuDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<MenuDto>> GetByIdAsync(int menuId)
        {
            try
            {
                var menu = await _menuRepository.GetByIdAsync(menuId);
                if (menu == null)
                    return Result.Fail<MenuDto>("Menu not found");

                return Result.Ok(ToDto(menu));
            }
            catch (Exception ex)
            {
                return Result.Fail<MenuDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<MenuDto>>> GetAllAsync(MenuFilterDto filter)
        {
            try
            {
                var menus = await _menuRepository.GetAllAsync(filter);
                var dtoList = menus.Select(ToDto);
                return Result.Ok(dtoList);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<MenuDto>>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<MenuDto>> UpdateAsync(int menuId, UpdateMenuDto dto, int UserBioId)
        {
            try
            {
                var menu = await _menuRepository.GetByIdAsync(menuId);
                if (menu == null)
                    return Result.Fail<MenuDto>("Menu not found");

                if (dto.ParentId == menuId)
                    return Result.Fail<MenuDto>("A menu cannot be its own parent.");

                if (dto.ParentId.HasValue)
                {
                    var parent = await _menuRepository.GetByIdAsync(dto.ParentId.Value);
                    if (parent == null)
                        return Result.Fail<MenuDto>("Parent menu does not exist.");
                }

                menu.ParentId = dto.ParentId;
                menu.MenuName = dto.MenuName;
                menu.ControllerName = dto.ControllerName;
                menu.DisplayOrder = dto.DisplayOrder;
                menu.IsActive = dto.IsActive;
                menu.UpdatedBy = UserBioId;
                menu.UpdateDate = DateTime.UtcNow;

                var result = await _menuRepository.UpdateAsync(menu);
                if (result.IsFailed)
                {
                    return Result.Fail<MenuDto>(result.Errors);
                }

                return Result.Ok(ToDto(menu));
            }
            catch (Exception ex)
            {
                return Result.Fail<MenuDto>($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(int menuId, int UserBioId)
        {
            try
            {
                var menu = await _menuRepository.GetByIdAsync(menuId);
                if (menu == null)
                    return Result.Fail("Menu not found");

                if (await _menuRepository.HasChildrenAsync(menuId))
                    return Result.Fail("Cannot delete a menu that still has child menus. Remove or reassign the children first.");

                menu.IsDelete = true;
                menu.UpdateDate = DateTime.UtcNow;
                menu.UpdatedBy = UserBioId;

                var result = await _menuRepository.UpdateAsync(menu);
                if (result.IsFailed)
                {
                    return Result.Fail(result.Errors);
                }

                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Result<List<MenuTreeDto>>> GetMenuTreeForRoleAsync(int roleId)
        {
            try
            {
                var menus = await _menuRepository.GetAllActiveAsync();
                var permissions = await _menuRoleMapRepository.GetByRoleIdAsync(roleId);

                var permByMenu = permissions
                    .Where(p => p.IsActive)
                    .ToDictionary(p => p.MenuId);

                // Group by parent ID. Using 0 for null keys to avoid Dictionary throw and nullability warning.
                var byParent = menus
                    .GroupBy(m => m.ParentId)
                    .ToDictionary(g => g.Key ?? 0, g => g.OrderBy(m => m.DisplayOrder).ToList());

                List<MenuTreeDto> BuildLevel(int? parentId)
                {
                    var result = new List<MenuTreeDto>();

                    if (!byParent.TryGetValue(parentId ?? 0, out var siblings))
                        return result;

                    foreach (var menu in siblings)
                    {
                        var children = BuildLevel(menu.MenuId);

                        permByMenu.TryGetValue(menu.MenuId, out var perm);
                        bool hasDirectAccess = perm != null;
                        bool hasChildAccess = children.Count > 0;

                        if (!hasDirectAccess && !hasChildAccess)
                            continue;

                        result.Add(new MenuTreeDto
                        {
                            MenuId = menu.MenuId,
                            MenuName = menu.MenuName,
                            DisplayOrder = menu.DisplayOrder,
                            Children = children
                        });
                    }

                    return result;
                }

                return Result.Ok(BuildLevel(null));
            }
            catch (Exception ex)
            {
                return Result.Fail<List<MenuTreeDto>>($"Unexpected error: {ex.Message}");
            }
        }

        private static MenuDto ToDto(Menu menu) => new()
        {
            MenuId = menu.MenuId,
            ParentId = menu.ParentId,
            MenuName = menu.MenuName,
            ControllerName = menu.ControllerName,
            DisplayOrder = menu.DisplayOrder,
            IsActive = menu.IsActive
        };
    }
}
