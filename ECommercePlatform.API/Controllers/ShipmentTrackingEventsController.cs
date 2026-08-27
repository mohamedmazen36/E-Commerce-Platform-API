using ECommercePlatform.Business.DTOs.ShipmentTrackingEvents;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class ShipmentTrackingEventsController : ControllerBase
    {
        private readonly IShipmentTrackingEventService _trackingEventService;

        public ShipmentTrackingEventsController(
            IShipmentTrackingEventService trackingEventService)
        {
            _trackingEventService = trackingEventService;
        }

        // GET: api/shipmenttrackingevents
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShipmentTrackingEventDto>>> GetAll()
        {
            var events = await _trackingEventService.GetAllAsync();
            return Ok(events);
        }

        // GET: api/shipmenttrackingevents/1
        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ShipmentTrackingEventDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Tracking Event ID.");

            var trackingEvent = await _trackingEventService.GetByIdAsync(id);

            if (trackingEvent == null)
                return NotFound("Tracking event not found.");

            return Ok(trackingEvent);
        }

        // GET: api/shipmenttrackingevents/shipment/1
        [HttpGet("shipment/{shipmentId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ShipmentTrackingEventDto>>> GetByShipmentId(
            long shipmentId)
        {
            if (shipmentId <= 0)
                return BadRequest("Invalid Shipment ID.");

            var events =
                await _trackingEventService.GetByShipmentIdAsync(shipmentId);

            return Ok(events);
        }

        // POST: api/shipmenttrackingevents
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShipmentTrackingEventDto>> Create(
            [FromBody] ShipmentTrackingEventRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _trackingEventService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create tracking event. Ensure ShipmentId is valid.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ShipmentTrackingEventId },
                result);
        }

        // PUT: api/shipmenttrackingevents/1
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] ShipmentTrackingEventRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Tracking Event ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _trackingEventService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Tracking event not found or data is invalid.");

            return Ok(new
            {
                message = "Tracking event updated successfully."
            });
        }

        // DELETE: api/shipmenttrackingevents/1
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Tracking Event ID.");

            var result = await _trackingEventService.DeleteAsync(id);

            if (!result)
                return NotFound("Tracking event not found.");

            return Ok(new
            {
                message = "Tracking event deleted successfully."
            });
        }
    }
}