using ECommercePlatform.Business.DTOs.Refunds;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class RefundsController : ControllerBase
    {
        private readonly IRefundService _service;

        public RefundsController(IRefundService service)
        {
            _service = service;
        }

        // GET: api/refunds
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RefundDto>>> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        // GET: api/refunds/5
        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RefundDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Refund ID.");

            var refund = await _service.GetByIdAsync(id);

            if (refund == null)
                return NotFound("Refund record not found.");

            return Ok(refund);
        }

        // GET: api/refunds/payment/10
        [HttpGet("payment/{paymentId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<RefundDto>>> GetByPaymentId(long paymentId)
        {
            if (paymentId <= 0)
                return BadRequest("Invalid Payment ID.");

            var items = await _service.GetByPaymentIdAsync(paymentId);

            return Ok(items);
        }

        // POST: api/refunds
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RefundDto>> Create(
            [FromBody] CreateRefundDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to process refund. Check PaymentId, ProcessedByUserId (if provided), and ensure Amount > 0.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.RefundId },
                result);
        }

        // PUT: api/refunds/5/status
        [HttpPut("{id:long}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromBody] UpdateRefundStatusDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Refund ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isUpdated = await _service.UpdateStatusAsync(id, dto);

            if (!isUpdated)
                return NotFound("Refund record not found or update failed.");

            return NoContent();
        }
    }
}