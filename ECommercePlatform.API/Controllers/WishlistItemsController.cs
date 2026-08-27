using ECommercePlatform.Business.DTOs.WishlistItems;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class WishlistItemsController : ControllerBase
    {
        private readonly IWishlistItemService _wishlistItemService;

        public WishlistItemsController(
            IWishlistItemService wishlistItemService)
        {
            _wishlistItemService = wishlistItemService;
        }

        [HttpGet]
        public async Task<ActionResult<List<WishlistItemDto>>> GetAll()
        {
            var items = await _wishlistItemService.GetAllAsync();

            return Ok(items);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<WishlistItemDto>> GetById(long id)
        {
            var item = await _wishlistItemService.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound(new
                {
                    message = $"Wishlist item with ID {id} not found."
                });
            }

            return Ok(item);
        }

        [HttpGet("wishlist/{wishlistId:long}")]
        public async Task<ActionResult<List<WishlistItemDto>>> GetByWishlistId(
            long wishlistId)
        {
            var items =
                await _wishlistItemService.GetByWishlistIdAsync(wishlistId);

            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<WishlistItemDto>> Create(
            [FromBody] CreateWishlistItemDto dto,
            [FromQuery] int currentUserId)
        {
            try
            {
                var createdItem =
                    await _wishlistItemService.CreateAsync(
                        dto,
                        currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdItem.WishlistItemId },
                    createdItem);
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
                await _wishlistItemService.DeleteAsync(
                    id,
                    currentUserId);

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