using ECommercePlatform.Business.DTOs.Roles;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // ==================================================
        // Get All Roles
        // Admin Only
        // ==================================================

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RoleDto>>> GetAll()
        {
            var roles = await _roleService.GetAllAsync();

            return Ok(roles);
        }

        // ==================================================
        // Get Role By Id
        // Admin Only
        // ==================================================

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDto>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Role ID.");

            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                return NotFound("Role not found.");

            return Ok(role);
        }

        // ==================================================
        // Create Role
        // Admin Only
        // ==================================================

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RoleDto>> Create(
            [FromBody] RoleRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdRole =
                await _roleService.CreateAsync(dto);

            if (createdRole == null)
                return BadRequest("Failed to create role.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdRole.RoleId },
                createdRole);
        }

        // ==================================================
        // Update Role
        // Admin Only
        // ==================================================

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDto>> Update(
            int id,
            [FromBody] RoleRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Role ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedRole =
                await _roleService.UpdateAsync(id, dto);

            if (updatedRole == null)
                return NotFound("Role not found.");

            return Ok(updatedRole);
        }

        // ==================================================
        // Delete Role
        // Admin Only
        // ==================================================

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Role ID.");

            var result =
                await _roleService.DeleteAsync(id);

            if (!result)
                return NotFound("Role not found.");

            return Ok(new
            {
                message = "Role deleted successfully."
            });
        }
    }
}