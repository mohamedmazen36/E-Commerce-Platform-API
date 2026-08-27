using ECommercePlatform.Business.DTOs.Coupons;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponsController : ControllerBase
    {
        private readonly ICouponService _couponService;

        public CouponsController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        // GET: api/coupons
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CouponDto>>> GetAll()
        {
            var coupons = await _couponService.GetAllAsync();

            return Ok(coupons);
        }

        // GET: api/coupons/1
        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CouponDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Coupon ID.");

            var coupon = await _couponService.GetByIdAsync(id);

            if (coupon == null)
                return NotFound("Coupon not found.");

            return Ok(coupon);
        }

        // GET: api/coupons/code/SUMMER2026
        [HttpGet("code/{code}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CouponDto>> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Invalid Coupon code.");

            var coupon = await _couponService.GetByCodeAsync(code);

            if (coupon == null)
                return NotFound("Coupon code not found.");

            return Ok(coupon);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        // POST: api/coupons
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CouponDto>> Create(
            [FromBody] CouponRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _couponService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create coupon. Ensure Code is unique, ExpiresAt > StartsAt, DiscountValue > 0, and limits are valid.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.CouponId },
                result);
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        // PUT: api/coupons/1
        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] CouponRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Coupon ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _couponService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Coupon not found or validation constraints failed.");

            return Ok(new
            {
                message = "Coupon updated successfully."
            });
        }

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        // DELETE: api/coupons/1
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Coupon ID.");

            var result = await _couponService.DeleteAsync(id);

            if (!result)
                return NotFound("Coupon not found.");

            return Ok(new
            {
                message = "Coupon deleted successfully."
            });
        }
    }
}