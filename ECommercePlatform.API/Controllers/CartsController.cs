using ECommercePlatform.Business.DTOs.Carts;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<List<CartDto>>> GetAll()
        {
            var carts = await _cartService.GetAllAsync();

            return Ok(carts);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<CartDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Cart ID.");

            var cart = await _cartService.GetByIdAsync(id);

            if (cart == null)
            {
                return NotFound(new
                {
                    message = $"Cart with ID {id} not found."
                });
            }

            return Ok(cart);
        }

        [HttpGet("user/{userId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<CartDto>> GetByUserId(long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var cart = await _cartService.GetByUserIdAsync(userId);

            if (cart == null)
            {
                return NotFound(new
                {
                    message = $"Cart for User ID {userId} not found."
                });
            }

            return Ok(cart);
        }

        // ==================================================
        // POST - Admin, Manager, Customer
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<CartDto>> Create(
            [FromBody] CreateCartDto dto,
            [FromQuery] int currentUserId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (currentUserId <= 0)
                return BadRequest("Invalid User ID.");

            try
            {
                var createdCart =
                    await _cartService.CreateAsync(dto, currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdCart.CartId },
                    createdCart);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // ==================================================
        // DELETE - Admin, Manager, Customer
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<IActionResult> Delete(
            long id,
            [FromQuery] int currentUserId)
        {
            if (id <= 0)
                return BadRequest("Invalid Cart ID.");

            if (currentUserId <= 0)
                return BadRequest("Invalid User ID.");

            try
            {
                await _cartService.DeleteAsync(id, currentUserId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}