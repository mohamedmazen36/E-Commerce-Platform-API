using ECommercePlatform.Business.DTOs.Shipments;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        // GET: api/shipments
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShipmentDto>>> GetAll()
        {
            var shipments = await _shipmentService.GetAllAsync();
            return Ok(shipments);
        }

        // GET: api/shipments/1
        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ShipmentDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipment ID.");

            var shipment = await _shipmentService.GetByIdAsync(id);

            if (shipment == null)
                return NotFound("Shipment not found.");

            return Ok(shipment);
        }

        // GET: api/shipments/order/1001
        [HttpGet("order/{orderId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ShipmentDto>>> GetByOrderId(long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var shipments =
                await _shipmentService.GetByOrderIdAsync(orderId);

            return Ok(shipments);
        }

        // POST: api/shipments
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShipmentDto>> Create(
            [FromBody] ShipmentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _shipmentService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create shipment. Ensure OrderId and ShippingMethodId are valid.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ShipmentId },
                result);
        }

        // PUT: api/shipments/1
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] ShipmentRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipment ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _shipmentService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Shipment not found or data is invalid.");

            return Ok(new
            {
                message = "Shipment updated successfully."
            });
        }

        // DELETE: api/shipments/1
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Shipment ID.");

            var result = await _shipmentService.DeleteAsync(id);

            if (!result)
                return NotFound("Shipment not found.");

            return Ok(new
            {
                message = "Shipment deleted successfully."
            });
        }
    }
}