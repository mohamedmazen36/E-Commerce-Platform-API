using ECommercePlatform.Business.DTOs.Wishlists;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class WishlistsController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistsController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<ActionResult<List<WishlistDto>>> GetAll()
        {
            var wishlists = await _wishlistService.GetAllAsync();
            return Ok(wishlists);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<WishlistDto>> GetById(long id)
        {
            var wishlist = await _wishlistService.GetByIdAsync(id);

            if (wishlist == null)
            {
                return NotFound(new
                {
                    message = $"Wishlist with ID {id} not found."
                });
            }

            return Ok(wishlist);
        }

        [HttpGet("user/{userId:long}")]
        public async Task<ActionResult<WishlistDto>> GetByUserId(long userId)
        {
            var wishlist = await _wishlistService.GetByUserIdAsync(userId);

            if (wishlist == null)
            {
                return NotFound(new
                {
                    message = $"Wishlist for User ID {userId} not found."
                });
            }

            return Ok(wishlist);
        }

        [HttpPost]
        public async Task<ActionResult<WishlistDto>> Create(
            [FromBody] CreateWishlistDto dto,
            [FromQuery] int currentUserId)
        {
            try
            {
                var createdWishlist =
                    await _wishlistService.CreateAsync(dto, currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdWishlist.WishlistId },
                    createdWishlist);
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

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            [FromQuery] int currentUserId)
        {
            try
            {
                await _wishlistService.DeleteAsync(id, currentUserId);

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