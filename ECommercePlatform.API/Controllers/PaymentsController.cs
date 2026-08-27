using ECommercePlatform.Business.DTOs.Payments;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/payments
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PaymentDto>>> GetAll()
        {
            var items = await _service.GetAllAsync();

            return Ok(items);
        }

        // GET: api/payments/5
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PaymentDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Payment ID.");

            var payment = await _service.GetByIdAsync(id);

            if (payment == null)
                return NotFound("Payment record not found.");

            return Ok(payment);
        }

        // GET: api/payments/order/10
        [HttpGet("order/{orderId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<PaymentDto>>> GetByOrderId(long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var items = await _service.GetByOrderIdAsync(orderId);

            return Ok(items);
        }

        // ==================================================
        // POST - Admin, Manager, Customer
        // ==================================================

        // POST: api/payments
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaymentDto>> Create(
            [FromBody] CreatePaymentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to process payment. Check OrderId and ensure Amount > 0.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.PaymentId },
                result);
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        // PUT: api/payments/5/status
        [HttpPut("{id:long}/status")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromBody] UpdatePaymentStatusDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Payment ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isUpdated = await _service.UpdateStatusAsync(id, dto);

            if (!isUpdated)
                return NotFound(
                    "Payment record not found or update failed.");

            return NoContent();
        }
    }
}