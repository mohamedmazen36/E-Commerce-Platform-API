using ECommercePlatform.Business.DTOs.UserRoles;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserRolesController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRolesController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        // ==================================================
        // Get All User Roles
        // Admin Only
        // ==================================================

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserRoleDto>>> GetAll()
        {
            var userRoles = await _userRoleService.GetAllAsync();

            return Ok(userRoles);
        }

        // ==================================================
        // Get Roles By User
        // Admin Only
        // ==================================================

        [HttpGet("user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<UserRoleDto>>> GetByUserId(
            long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var userRoles =
                await _userRoleService.GetByUserIdAsync(userId);

            return Ok(userRoles);
        }

        // ==================================================
        // Assign Role
        // Admin Only
        // ==================================================

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserRoleDto>> AssignRole(
            [FromBody] AssignUserRoleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result =
                await _userRoleService.AssignRoleAsync(dto);

            if (result == null)
            {
                return BadRequest(
                    "Failed to assign role. It may already be assigned or the data is invalid.");
            }

            return CreatedAtAction(
                nameof(GetByUserId),
                new { userId = result.UserId },
                result);
        }

        // ==================================================
        // Remove Role
        // Admin Only
        // ==================================================

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveRole(
            [FromQuery] long userId,
            [FromQuery] int roleId)
        {
            if (userId <= 0 || roleId <= 0)
                return BadRequest(
                    "Invalid User ID or Role ID.");

            var result =
                await _userRoleService.RemoveRoleAsync(
                    userId,
                    roleId);

            if (!result)
                return NotFound(
                    "User role mapping not found.");

            return Ok(new
            {
                message = "Role removed from user successfully."
            });
        }
    }
}