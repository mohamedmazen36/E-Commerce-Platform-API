using ECommercePlatform.Business.DTOs.OrderAddresses;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderAddressesController : ControllerBase
    {
        private readonly IOrderAddressService _orderAddressService;

        public OrderAddressesController(IOrderAddressService orderAddressService)
        {
            _orderAddressService = orderAddressService;
        }

        // ==================================================
        // GET ALL - Admin, Manager
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<List<OrderAddressDto>>> GetAll()
        {
            var addresses = await _orderAddressService.GetAllAsync();
            return Ok(addresses);
        }

        // ==================================================
        // GET BY ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<OrderAddressDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Address ID.");

            var address = await _orderAddressService.GetByIdAsync(id);

            if (address == null)
            {
                return NotFound(new
                {
                    message = $"Order address with ID {id} not found."
                });
            }

            return Ok(address);
        }

        // ==================================================
        // GET BY ORDER ID - Admin, Manager, Customer
        // ==================================================

        [HttpGet("order/{orderId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<List<OrderAddressDto>>> GetByOrderId(
            long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var addresses =
                await _orderAddressService.GetByOrderIdAsync(orderId);

            return Ok(addresses);
        }

        // ==================================================
        // POST - Admin, Manager, Customer
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<OrderAddressDto>> Create(
            [FromBody] CreateOrderAddressDto dto,
            [FromQuery] int currentUserId)
        {
            try
            {
                var createdAddress =
                    await _orderAddressService.CreateAsync(
                        dto,
                        currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdAddress.OrderAddressId },
                    createdAddress);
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
        // PUT - Admin, Manager, Customer
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] CreateOrderAddressDto dto,
            [FromQuery] int currentUserId)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Address ID.");

            try
            {
                await _orderAddressService.UpdateAsync(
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
        // DELETE - Admin, Manager, Customer
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<IActionResult> Delete(
            long id,
            [FromQuery] int currentUserId)
        {
            if (id <= 0)
                return BadRequest("Invalid Order Address ID.");

            try
            {
                await _orderAddressService.DeleteAsync(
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

