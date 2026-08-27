using ECommercePlatform.Business.DTOs.InventoryReservations;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryReservationsController : ControllerBase
    {
        private readonly IInventoryReservationService _service;

        public InventoryReservationsController(IInventoryReservationService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager
        // ==================================================

        // GET: api/inventoryreservations?pageNumber=1&pageSize=10
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InventoryReservationDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("Invalid pagination values.");

            var items = await _service.GetAllAsync(pageNumber, pageSize);

            return Ok(items);
        }

        // GET: api/inventoryreservations/1
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryReservationDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory Reservation ID.");

            var reservation = await _service.GetByIdAsync(id);

            if (reservation == null)
                return NotFound("Inventory reservation not found.");

            return Ok(reservation);
        }

        // GET: api/inventoryreservations/inventory/10
        [HttpGet("inventory/{inventoryId:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<InventoryReservationDto>>> GetByInventoryId(
            long inventoryId)
        {
            if (inventoryId <= 0)
                return BadRequest("Invalid Inventory ID.");

            var items = await _service.GetByInventoryIdAsync(inventoryId);

            return Ok(items);
        }

        // GET: api/inventoryreservations/order/5
        [HttpGet("order/{orderId:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<InventoryReservationDto>>> GetByOrderId(
            long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var items = await _service.GetByOrderIdAsync(orderId);

            return Ok(items);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/inventoryreservations
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InventoryReservationDto>> Create(
            [FromBody] InventoryReservationRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
            {
                return BadRequest(
                    "Failed to create inventory reservation. Ensure valid InventoryId, OrderId, and Quantity > 0.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.InventoryReservationId },
                result);
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        // PUT: api/inventoryreservations/1/status
        [HttpPut("{id:long}/status")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromBody] UpdateReservationStatusDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory Reservation ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateStatusAsync(id, dto);

            if (!result)
                return NotFound("Inventory reservation not found.");

            return Ok(new
            {
                message = "Reservation status updated successfully."
            });
        }

        // ==================================================
        // DELETE - Admin
        // ==================================================

        // DELETE: api/inventoryreservations/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Inventory Reservation ID.");

            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound("Inventory reservation not found.");

            return NoContent();
        }
    }
}