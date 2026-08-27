using System.Collections.Generic;
using System.Threading.Tasks;
using ECommercePlatform.Business.DTOs.CartItem;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartItemsController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        public CartItemsController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        // GET: api/cartitems/1
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CartItemDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Cart Item ID.");

            var item = await _cartItemService.GetByIdAsync(id);

            if (item == null)
                return NotFound("Cart item not found.");

            return Ok(item);
        }

        // GET: api/cartitems/cart/1
        [HttpGet("cart/{cartId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<CartItemDto>>> GetByCartId(long cartId)
        {
            if (cartId <= 0)
                return BadRequest("Invalid Cart ID.");

            var items = await _cartItemService.GetByCartIdAsync(cartId);

            return Ok(items);
        }

        // POST: api/cartitems
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CartItemDto>> Create(
            [FromBody] CreateCartItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _cartItemService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.CartItemId },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/cartitems/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CartItemDto>> Update(
            long id,
            [FromBody] UpdateCartItemDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Cart Item ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _cartItemService.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound("Cart item not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/cartitems/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Cart Item ID.");

            try
            {
                var deleted = await _cartItemService.DeleteAsync(id);

                if (!deleted)
                    return NotFound("Cart item not found.");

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