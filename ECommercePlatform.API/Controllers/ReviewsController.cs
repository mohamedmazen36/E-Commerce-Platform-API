using ECommercePlatform.Business.DTOs.Reviews;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // ==================================================
        // GET - All Reviews
        // Admin + Manager + Customer
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ReviewDto>>> GetAll()
        {
            var reviews = await _reviewService.GetAllAsync();
            return Ok(reviews);
        }

        // ==================================================
        // GET - Review By Id
        // Admin + Manager + Customer
        // ==================================================

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Review ID.");

            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound("Review not found.");

            return Ok(review);
        }

        // ==================================================
        // GET - Reviews By Product
        // Admin + Manager + Customer
        // ==================================================

        [HttpGet("product/{productId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ReviewDto>>> GetByProductId(
            long productId)
        {
            if (productId <= 0)
                return BadRequest("Invalid Product ID.");

            var reviews =
                await _reviewService.GetByProductIdAsync(productId);

            return Ok(reviews);
        }

        // ==================================================
        // GET - Reviews By User
        // Admin + Manager + Customer
        // ==================================================

        [HttpGet("user/{userId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ReviewDto>>> GetByUserId(
            long userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid User ID.");

            var reviews =
                await _reviewService.GetByUserIdAsync(userId);

            return Ok(reviews);
        }

        // ==================================================
        // POST - Create Review
        // Customer Only
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ReviewDto>> Create(
            [FromBody] ReviewRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _reviewService.AddAsync(dto);

            if (result == null)
                return BadRequest(
                    "Failed to create review. Rating must be between 1 and 5, and each user can only review a product once.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ReviewId },
                result);
        }

        // ==================================================
        // PUT - Update Review
        // Customer Only
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] ReviewRequestDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Review ID.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _reviewService.UpdateAsync(id, dto);

            if (!result)
                return NotFound(
                    "Review not found, rating is out of range, or a duplicate review exists for this user and product.");

            return Ok(new
            {
                message = "Review updated successfully."
            });
        }

        // ==================================================
        // DELETE - Delete Review
        // Admin + Manager
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Review ID.");

            var result = await _reviewService.DeleteAsync(id);

            if (!result)
                return NotFound("Review not found.");

            return Ok(new
            {
                message = "Review deleted successfully."
            });
        }
    }
}