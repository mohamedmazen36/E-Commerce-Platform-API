using ECommercePlatform.Business.DTOs.CouponUsages;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponUsagesController : ControllerBase
    {
        private readonly ICouponUsageService _service;

        public CouponUsagesController(ICouponUsageService service)
        {
            _service = service;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/couponusages/1
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CouponUsageDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid CouponUsage ID.");

            var usage = await _service.GetByIdAsync(id);

            if (usage == null)
                return NotFound("Coupon usage log not found.");

            return Ok(usage);
        }

        // GET: api/couponusages/order/10
        [HttpGet("order/{orderId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CouponUsageDto>> GetByOrderId(long orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid Order ID.");

            var usage = await _service.GetByOrderIdAsync(orderId);

            if (usage == null)
                return NotFound("No coupon usage found for this order.");

            return Ok(usage);
        }

        // GET: api/couponusages/user/5
        [HttpGet("user/{userId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<CouponUsageDto>>> GetByUserId(long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var usages = await _service.GetByUserIdAsync(userId);

            return Ok(usages);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/couponusages
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CouponUsageDto>> Create(
            [FromBody] CouponUsageRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to log coupon usage. Ensure Coupon exists/active, DiscountAmount >= 0, and Coupon isn't already used for this Order.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.CouponUsageId },
                result);
        }

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        // DELETE: api/couponusages/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid CouponUsage ID.");

            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound("Coupon usage log not found.");

            return Ok(new
            {
                message = "Coupon usage log deleted successfully."
            });
        }
    }
}