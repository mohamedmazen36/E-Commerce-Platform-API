using System.Collections.Generic;
using System.Threading.Tasks;
using ECommercePlatform.Business.DTOs.OrderItem;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemsController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // ==================================================
        // GET BY ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderItemDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Item ID.");

            var item = await _orderItemService.GetByIdAsync(id);

            if (item == null)
                return NotFound("Order item not found.");

            return Ok(item);
        }

        // ==================================================
        // GET BY ORDER ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("order/{orderId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<OrderItemDto>>> GetByOrderId(
            long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var items =
                await _orderItemService.GetByOrderIdAsync(orderId);

            return Ok(items);
        }

        // ==================================================
        // POST - Admin, Manager, Customer
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OrderItemDto>> Create(
            [FromBody] CreateOrderItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result =
                    await _orderItemService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.OrderItemId },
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

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderItemDto>> Update(
            long id,
            [FromBody] UpdateOrderItemDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Item ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result =
                    await _orderItemService.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound("Order item not found.");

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

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Item ID.");

            var success =
                await _orderItemService.DeleteAsync(id);

            if (!success)
                return NotFound("Order item not found.");

            return Ok(new
            {
                message = "Order item deleted successfully."
            });
        }
    }
}

