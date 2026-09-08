using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qlabs.Middleware;

namespace Qlabs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : BaseController
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] MenuFilterDto filter)
        {
            var result = await _menuService.GetAllAsync(filter);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _menuService.GetByIdAsync(id);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Menu not found" });

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMenuDto dto)
        {
            if( CurrentUserBioId <= 0)  
                return BadRequest("Invalid UserBio_ID");

            var result = await _menuService.CreateAsync(dto, CurrentUserBioId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(new { Message = "Successfully saved" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuDto dto)
        {
            var result = await _menuService.UpdateAsync(id, dto, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Menu not found" });

            return Ok(new { Message = "Successfully updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _menuService.DeleteAsync(id, CurrentUserBioId);
            if (result.IsFailed)
                return NotFound(new { Message = result.Errors.FirstOrDefault()?.Message ?? "Menu not found" });

            return Ok(new { Message = "Menu deleted successfully" });
        }

        [BypassMenuPermission]
        [HttpGet("my-menu")]
        public async Task<IActionResult> GetMyMenu()
        {
            var result = await _menuService.GetMenuTreeForRoleAsync(CurrentRoleId);
            if (result.IsFailed)
            {
                return BadRequest(result.Errors.Select(e => e.Message));
            }
            return Ok(result.Value);
        }
    }
}
