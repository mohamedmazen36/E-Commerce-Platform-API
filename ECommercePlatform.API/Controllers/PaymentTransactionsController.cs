using ECommercePlatform.Business.DTOs.PaymentTransactions;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentTransactionsController : ControllerBase
    {
        private readonly IPaymentTransactionService _service;

        public PaymentTransactionsController(IPaymentTransactionService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/paymenttransactions
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PaymentTransactionDto>>> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        // GET: api/paymenttransactions/5
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PaymentTransactionDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid PaymentTransaction ID.");

            var transaction = await _service.GetByIdAsync(id);

            if (transaction == null)
                return NotFound("Payment transaction record not found.");

            return Ok(transaction);
        }

        // GET: api/paymenttransactions/payment/10
        [HttpGet("payment/{paymentId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<PaymentTransactionDto>>> GetByOrderId(long paymentId)
        {
            if (paymentId <= 0)
                return BadRequest("Invalid Payment ID.");

            var items = await _service.GetByPaymentIdAsync(paymentId);

            return Ok(items);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/paymenttransactions
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaymentTransactionDto>> Create(
            [FromBody] CreatePaymentTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to process payment transaction. Check PaymentId and ensure Amount > 0.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.PaymentTransactionId },
                result);
        }
    }
}