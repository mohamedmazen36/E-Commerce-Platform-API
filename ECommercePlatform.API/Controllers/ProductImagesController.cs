using ECommercePlatform.Business.DTOs.ProductImages;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductImagesController : ControllerBase
    {
        private readonly IProductImageService _productImageService;

        public ProductImagesController(
            IProductImageService productImageService)
        {
            _productImageService = productImageService;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<List<ProductImageDto>>> GetAll()
        {
            var images = await _productImageService.GetAllAsync();

            return Ok(images);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<ProductImageDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Image ID.");

            var image = await _productImageService.GetByIdAsync(id);

            if (image == null)
            {
                return NotFound(new
                {
                    message = $"Product Image with ID {id} not found."
                });
            }

            return Ok(image);
        }

        [HttpGet("product/{productId:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<List<ProductImageDto>>> GetByProductId(
            long productId)
        {
            if (productId <= 0)
                return BadRequest("Invalid Product ID.");

            var images =
                await _productImageService.GetByProductIdAsync(productId);

            return Ok(images);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ProductImageDto>> Create(
            [FromBody] CreateProductImageDto dto)
        {
            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });

            try
            {
                var createdImage =
                    await _productImageService.CreateAsync(
                        dto,
                        (int)currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdImage.ProductImageId },
                    createdImage);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // ==================================================
        // PUT - Admin, Manager
        // ==================================================

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] CreateProductImageDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Image ID.");

            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });

            try
            {
                await _productImageService.UpdateAsync(
                    id,
                    dto,
                    (int)currentUserId);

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

        // ==================================================
        // DELETE - Admin, Manager
        // ==================================================

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Product Image ID.");

            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });

            try
            {
                await _productImageService.DeleteAsync(
                    id,
                    (int)currentUserId);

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

