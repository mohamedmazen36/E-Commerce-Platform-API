using ECommercePlatform.Business.DTOs.User;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // ==================================================
        // Get All Users
        // Admin + Manager
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _userService.GetAllAsync();

            return Ok(users);
        }

        // ==================================================
        // Get User By Id
        // Admin + Manager
        // ==================================================

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid User ID.");

            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // ==================================================
        // Create User
        // Admin Only
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDto>> Create(
            UserRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid user data.");

            var user = await _userService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.Id },
                user);
        }

        // ==================================================
        // Update User
        // Admin Only
        // ==================================================

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> Update(
            long id,
            UserRequestDto dto)
        {
            if (id <= 0 || dto == null)
                return BadRequest("Invalid request data.");

            var user = await _userService.UpdateAsync(id, dto);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // ==================================================
        // Delete User
        // Admin Only
        // ==================================================

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid User ID.");

            var result = await _userService.DeleteAsync(id);

            if (!result)
                return NotFound("User not found.");

            return NoContent();
        }
    }
}