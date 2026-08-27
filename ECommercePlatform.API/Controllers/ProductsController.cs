
using ECommercePlatform.Business.DTOs.Products;
using ECommercePlatform.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommercePlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // ==================================================
        // GET - Admin, Manager, Customer
        // ==================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Admin,Manager,Customer")]
        public async Task<ActionResult<ProductDto>> GetById(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid Product ID.");

            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = $"Product with ID {id} not found."
                });
            }

            return Ok(product);
        }

        // ==================================================
        // POST - Admin, Manager
        // ==================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ProductDto>> Create(
            [FromBody] CreateProductDto dto)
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
                var createdProduct =
                    await _productService.CreateAsync(
                        dto,
                        (int)currentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdProduct.ProductId },
                    createdProduct);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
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
            [FromBody] CreateProductDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Product ID.");

            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });

            try
            {
                await _productService.UpdateAsync(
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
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
                return BadRequest("Invalid Product ID.");

            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(userIdClaim, out var currentUserId))
                return Unauthorized(new
                {
                    message = "Invalid user identity."
                });

            try
            {
                await _productService.DeleteAsync(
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

