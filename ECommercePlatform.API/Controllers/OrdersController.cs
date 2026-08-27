using ECommercePlatform.Business.DTOs.Orders;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ==================================================
        // GET - Admin, Manager
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<List<OrderDto>>> GetAll()
        {
            var orders = await _orderService.GetAllAsync();
            return Ok(orders);
        }

        // ==================================================
        // GET BY ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<OrderDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Order ID.");

            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound(new
                {
                    message = $"Order with ID {id} not found."
                });
            }

            return Ok(order);
        }

        // ==================================================
        // GET BY USER - Admin, Manager
        // ==================================================

        [HttpGet("user/{userId:long}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<List<OrderDto>>> GetByUserId(long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var orders = await _orderService.GetByUserIdAsync(userId);

            return Ok(orders);
        }

        // ==================================================
        // GET BY ORDER NUMBER - Admin, Manager, Customer
        // ==================================================

        [HttpGet("number/{orderNumber}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<OrderDto>> GetByOrderNumber(
            string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return BadRequest("Invalid Order Number.");

            var order =
                await _orderService.GetByOrderNumberAsync(orderNumber);

            if (order == null)
            {
                return NotFound(new
                {
                    message =
                        $"Order with number '{orderNumber}' not found."
                });
            }

            return Ok(order);
        }

        // ==================================================
        // POST - Admin, Manager, Customer
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<OrderDto>> Create(
            [FromBody] CreateOrderDto dto,
            [FromQuery] int currentUserId)
        {
            try
            {
                var createdOrder =
                    await _orderService.CreateAsync(
                        dto,
                        currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdOrder.OrderId },
                    createdOrder);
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
        // PUT - Admin, Manager
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] CreateOrderDto dto,
            [FromQuery] int currentUserId)
        {
            try
            {
                await _orderService.UpdateAsync(
                    id,
                    dto,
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
        public async Task<IActionResult> Delete(
            long id,
            [FromQuery] int currentUserId)
        {
            try
            {
                await _orderService.DeleteAsync(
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

